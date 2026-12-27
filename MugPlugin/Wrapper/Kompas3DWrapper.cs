namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;

    /// <summary>Операции API 5 с новой деталью КОМПАС-3D.</summary>
    internal sealed class Kompas3DWrapper
    {
        /// <summary>Идентификатор приложения Automation.</summary>
        private const string ApplicationId = "KOMPAS.Application.5";

        /// <summary>Сервер зарегистрирован, но ещё не запущен.</summary>
        private const int Unavailable = unchecked((int)0x800401E3);

        /// <summary>Главный компонент детали.</summary>
        private const int TopPart = -1;

        /// <summary>Плоскость сечения ручки XOY.</summary>
        private const short PlaneXoy = 1;

        /// <summary>Плоскость профиля кружки XOZ.</summary>
        private const short PlaneXoz = 2;

        /// <summary>Тип объекта «Эскиз».</summary>
        private const short Sketch = 5;

        /// <summary>Тип смещённой плоскости (o3d_planeOffset).</summary>
        private const short OffsetPlane = 14;

        /// <summary>Вращение основания.</summary>
        private const short BaseRotation = 27;

        /// <summary>Приклеивание вращением.</summary>
        private const short BossRotation = 28;

        /// <summary>Основная линия контура.</summary>
        private const int OutlineStyle = 1;

        /// <summary>Осевая линия эскиза.</summary>
        private const int AxisStyle = 3;

        /// <summary>Прямое направление вращения.</summary>
        private const short Forward = 0;

        /// <summary>Вращение в двух направлениях.</summary>
        private const short Both = 2;

        /// <summary>Подключённое приложение.</summary>
        private KompasObject _kompas;

        /// <summary>
        /// Документ, созданный текущим вызовом построителя.
        /// </summary>
        private ksDocument3D _document;

        /// <summary>Основной компонент нового документа.</summary>
        private ksPart _part;

        /// <summary>Текущий эскиз операции вращения.</summary>
        private ksEntity _currentSketch;

        /// <summary>Определение эскиза до выхода из редактора.</summary>
        private ksSketchDefinition _editing;

        /// <summary>Редактор двумерных примитивов эскиза.</summary>
        private ksDocument2D _drawing;

        /// <summary>Получает описание текущего этапа построения.</summary>
        internal string Stage { get; private set; }

        /// <summary>
        /// Подключается к открытому сеансу или создаёт его.
        /// </summary>
        internal void Connect()
        {
            Stage = "Подключение к КОМПАС-3D";
            Type type = Type.GetTypeFromProgID(ApplicationId);
            if (type == null)
            {
                const string Message =
                    "Проверьте установку КОМПАС-3D x64 и API 5.";
                throw new InvalidOperationException(Message);
            }

            object application;
            try
            {
                application = Marshal.GetActiveObject(ApplicationId);
            }
            catch (COMException error) when (error.ErrorCode == Unavailable)
            {
                application = Activator.CreateInstance(type);
            }

            _kompas = Require<KompasObject>(application);
            _kompas.Visible = true;
            _kompas.ActivateControllerAPI();
        }

        /// <summary>Создаёт новый видимый документ детали.</summary>
        /// <returns>Созданный документ.</returns>
        internal ksDocument3D CreatePart()
        {
            Stage = "Создание детали";
            object model = _kompas.Document3D();
            var document = Require<ksDocument3D>(model);
            Check(document.Create(false, true), "Документ не создан.");

            // Право на закрытие появляется только после успешного Create.
            _document = document;
            _part = Require<ksPart>((object)document.GetPart(TopPart));
            return _document;
        }

        /// <summary>Выбирает плоскость продольного сечения.</summary>
        /// <returns>Базовая плоскость XOZ.</returns>
        internal ksEntity GetBasePlane()
        {
            Stage = "Эскиз корпуса";
            object plane = _part.GetDefaultEntity(PlaneXoz);
            return Require<ksEntity>(plane);
        }

        /// <summary>Выбирает плоскость сечения ручки на отметке S.</summary>
        /// <param name="offset">
        /// Смещение от середины кружки в мм. Плюс направлен к ободу.
        /// </param>
        /// <returns>Плоскость XOY или параллельная ей плоскость.</returns>
        internal ksEntity GetHandlePlane(double offset)
        {
            Stage = "Плоскость ручки";
            object reference = _part.GetDefaultEntity(PlaneXoy);
            var baseline = Require<ksEntity>(reference);
            if (offset == 0)
            {
                return baseline;
            }

            object entity = _part.NewEntity(OffsetPlane);
            var plane = Require<ksEntity>(entity);
            plane.name = "Плоскость ручки";
            object data = plane.GetDefinition();
            var definition = Require<ksPlaneOffsetDefinition>(data);
            Check(
                definition.SetPlane(baseline),
                "Не задана базовая плоскость XOY.");

            // В профиле корпуса на XOZ высота увеличивается против
            // нормали к XOY. Прямое смещение ведёт к дну кружки.
            definition.direction = offset < 0;
            definition.offset = Math.Abs(offset);
            Check(plane.Create(), "Не удалось сместить плоскость ручки.");
            return plane;
        }

        /// <summary>Открывает эскиз на выбранной плоскости.</summary>
        /// <param name="plane">Плоскость построения.</param>
        /// <returns>Эскиз текущего профиля.</returns>
        internal ksEntity CreateSketch(ksEntity plane)
        {
            Stage = "Создание эскиза";
            object entity = _part.NewEntity(Sketch);
            _currentSketch = Require<ksEntity>(entity);
            object data = _currentSketch.GetDefinition();
            var definition = Require<ksSketchDefinition>(data);
            Check(definition.SetPlane(plane), "Не задана плоскость.");
            Check(_currentSketch.Create(), "Не удалось создать эскиз.");

            object drawing = definition.BeginEdit();
            _editing = definition;
            _drawing = Require<ksDocument2D>(drawing);
            return _currentSketch;
        }

        /// <summary>Проводит основную линию профиля.</summary>
        /// <param name="x1">Абсцисса начала.</param>
        /// <param name="y1">Ордината начала.</param>
        /// <param name="x2">Абсцисса конца.</param>
        /// <param name="y2">Ордината конца.</param>
        internal void AddLine(double x1, double y1, double x2, double y2)
        {
            int line = _drawing.ksLineSeg(x1, y1, x2, y2, OutlineStyle);
            Check(line != 0, "Не удалось построить отрезок.");
        }

        /// <summary>Строит ось вращения в эскизе.</summary>
        /// <param name="x1">Абсцисса начала.</param>
        /// <param name="y1">Ордината начала.</param>
        /// <param name="x2">Абсцисса конца.</param>
        /// <param name="y2">Ордината конца.</param>
        internal void AddAxis(double x1, double y1, double x2, double y2)
        {
            int line = _drawing.ksLineSeg(x1, y1, x2, y2, AxisStyle);
            Check(line != 0, "Не удалось построить осевую линию.");
        }

        /// <summary>Строит окружность сечения ручки.</summary>
        /// <param name="x">Абсцисса центра.</param>
        /// <param name="y">Ордината центра.</param>
        /// <param name="radius">Радиус сечения, мм.</param>
        internal void AddCircle(double x, double y, double radius)
        {
            int circle = _drawing.ksCircle(x, y, radius, OutlineStyle);
            Check(circle != 0, "Не удалось построить окружность.");
        }

        /// <summary>Завершает редактирование эскиза.</summary>
        internal void FinishSketch()
        {
            Check(_editing.EndEdit(), "Не удалось завершить эскиз.");
            _drawing = null;
            _editing = null;
            _currentSketch = null;
        }

        /// <summary>Вращает профиль корпуса или приклеивает ручку.</summary>
        /// <param name="sketch">Завершённый эскиз с осевой линией.</param>
        /// <param name="angle">Суммарный угол вращения в градусах.</param>
        /// <param name="isBase">Признак создания основания.</param>
        /// <returns>Операция в дереве модели.</returns>
        internal ksEntity RevolveSketch(
            ksEntity sketch,
            double angle,
            bool isBase)
        {
            Stage = isBase ? "Вращение корпуса" : "Приклеивание ручки";
            short type = isBase ? BaseRotation : BossRotation;
            var feature = Require<ksEntity>((object)_part.NewEntity(type));
            feature.name = isBase ? "Корпус" : "Ручка";
            object definition = feature.GetDefinition();
            if (isBase)
            {
                var body = Require<ksBaseRotatedDefinition>(definition);
                Check(body.SetSketch(sketch), "Не задан профиль корпуса.");
                Check(
                    body.SetThinParam(false, Forward, 0, 0),
                    "Не заданы параметры сплошного тела.");
                SetRotation((object)body.RotatedParam(), Forward);
                Check(body.SetSideParam(true, angle), "Не задан угол.");
            }
            else
            {
                var handle = Require<ksBossRotatedDefinition>(definition);
                Check(handle.SetSketch(sketch), "Не задано сечение ручки.");
                Check(
                    handle.SetThinParam(false, Forward, 0, 0),
                    "Не заданы параметры сечения ручки.");
                SetRotation((object)handle.RotatedParam(), Both);
                double half = angle / 2;
                Check(handle.SetSideParam(true, half), "Не задан угол.");
                Check(handle.SetSideParam(false, half), "Не задан угол.");
            }

            Check(feature.Create(), "КОМПАС-3D отклонил вращение.");
            return feature;
        }

        /// <summary>
        /// Проверяет объединение ручки и стенки в одно тело.
        /// </summary>
        internal void UpdateModel()
        {
            Stage = "Перестроение кружки";
            Check(_document.RebuildDocument(), "Не удалось обновить модель.");
            object collection = _part.BodyCollection();
            var bodies = Require<ksBodyCollection>(collection);
            Check(bodies.GetCount() == 1, "Не получено единое тело.");
        }

        /// <summary>Закрывает деталь текущей итерации теста.</summary>
        internal void CloseTestPart()
        {
            Stage = "Закрытие тестовой детали";
            Check(_document.close(), "Не удалось закрыть тестовую деталь.");
            _document = null;
        }

        /// <summary>Завершает прерванное построение новой детали.</summary>
        /// <returns>Пояснение, если остался незакрытый документ.</returns>
        internal string Abort()
        {
            if (_document == null)
            {
                return string.Empty;
            }

            const string Warning =
                " Проверьте незавершённую деталь в КОМПАС-3D.";
            try
            {
                if (_editing != null && !_editing.EndEdit())
                {
                    return Warning;
                }

                return _document.close() ? string.Empty : Warning;
            }
            catch (COMException)
            {
                return Warning;
            }
            catch (InvalidComObjectException)
            {
                return Warning;
            }
        }

        /// <summary>
        /// Освобождает ссылки, оставляя готовую деталь открытой.
        /// </summary>
        internal void Detach()
        {
            _drawing = null;
            _editing = null;
            _currentSketch = null;
            _part = null;
            _document = null;
            _kompas = null;
        }

        /// <summary>Проверяет тип объекта, предоставленного САПР.</summary>
        /// <typeparam name="T">Требуемый интерфейс API 5.</typeparam>
        /// <param name="value">Объект, полученный от КОМПАС-3D.</param>
        /// <returns>Проверенный интерфейс.</returns>
        private static T Require<T>(object value)
            where T : class
        {
            if (value is T result)
            {
                return result;
            }

            string name = typeof(T).Name;
            string message = $"Не получен интерфейс {name}.";
            throw new InvalidOperationException(message);
        }

        /// <summary>Прерывает построение при отказе операции.</summary>
        /// <param name="success">Результат вызова API.</param>
        /// <param name="message">Причина остановки.</param>
        private static void Check(bool success, string message)
        {
            if (!success)
            {
                throw new InvalidOperationException(message);
            }
        }

        /// <summary>Устанавливает направление вращения контура.</summary>
        /// <param name="value">Параметры вращения API 5.</param>
        /// <param name="direction">Одно или оба направления.</param>
        private static void SetRotation(object value, short direction)
        {
            var rotation = Require<ksRotatedParam>(value);
            rotation.toroidShape = true;
            rotation.direction = direction;
        }
    }
}
