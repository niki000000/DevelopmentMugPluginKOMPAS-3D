namespace Wrapper
{
    using System;
    using System.Diagnostics;
    using System.Linq;
    using Core;

    /// <summary>Строит кружку по размерам, введённым в форме.</summary>
    public sealed class MugBuilder
    {
        /// <summary>Доступ к операциям КОМПАС-3D.</summary>
        private readonly Kompas3DWrapper _wrapper;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MugBuilder"/>.
        /// </summary>
        public MugBuilder()
        {
            _wrapper = new Kompas3DWrapper();
        }

        /// <summary>Создаёт корпус и приклеивает к нему ручку.</summary>
        /// <param name="parameters">Размеры текущей кружки, мм.</param>
        /// <exception cref="ArgumentNullException">
        /// Размеры не переданы.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Заданы недопустимые размеры.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// КОМПАС-3D не завершил построение.
        /// </exception>
        public void Build(Parameters parameters)
        {
            Build(parameters, closeAfterBuild: false);
        }

        /// <summary>
        /// Строит одну кружку и по запросу закрывает только эту деталь.
        /// </summary>
        /// <param name="parameters">Размеры текущей кружки, мм.</param>
        /// <param name="closeAfterBuild">
        /// Закрыть результат без сохранения при нагрузочном тестировании.
        /// </param>
        /// <returns>Время построения без закрытия документа.</returns>
        public TimeSpan Build(Parameters parameters, bool closeAfterBuild)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            var errors = parameters.Validate();
            if (errors.Count != 0)
            {
                string message = string.Join(
                    Environment.NewLine,
                    errors.Values.Distinct());
                throw new ArgumentException(message, nameof(parameters));
            }

            try
            {
                var timer = Stopwatch.StartNew();
                _wrapper.Connect();
                _wrapper.CreatePart();
                BuildBody(parameters);
                BuildHandle(parameters);
                _wrapper.UpdateModel();
                timer.Stop();
                if (closeAfterBuild)
                {
                    _wrapper.CloseTestPart();
                }

                return timer.Elapsed;
            }
            catch (Exception error)
            {
                string message = $"{_wrapper.Stage}. {error.Message}";
                string cleanup = _wrapper.Abort();
                throw new InvalidOperationException(message + cleanup, error);
            }
            finally
            {
                _wrapper.Detach();
            }
        }

        /// <summary>
        /// Вращает профиль корпуса вместе с дном вокруг оси Z.
        /// </summary>
        /// <param name="parameters">Размеры L, H, R и B.</param>
        private void BuildBody(Parameters parameters)
        {
            double top = parameters.HeightL / 2;
            double bottom = -top;
            double floor = parameters.InnerBottomZ;
            double outside = parameters.BodyDiameterR / 2;
            double inside = parameters.InnerRadius;

            var plane = _wrapper.GetBasePlane();
            var sketch = _wrapper.CreateSketch(plane);
            _wrapper.AddAxis(0, bottom, 0, top);
            _wrapper.AddLine(0, bottom, outside, bottom);
            _wrapper.AddLine(outside, bottom, outside, top);
            _wrapper.AddLine(outside, top, inside, top);
            _wrapper.AddLine(inside, top, inside, floor);
            _wrapper.AddLine(inside, floor, 0, floor);
            _wrapper.AddLine(0, floor, 0, bottom);
            _wrapper.FinishSketch();
            _wrapper.RevolveSketch(sketch, 360, isBase: true);
        }

        /// <summary>
        /// Строит ручку на высоте L/2 + S от нижней грани кружки.
        /// </summary>
        /// <param name="parameters">Размеры корпуса, стенки и ручки.</param>
        private void BuildHandle(Parameters parameters)
        {
            double section = parameters.HandleThicknessM / 2;
            double path = (parameters.HandleOuterDiameterN / 2) - section;
            double opening = path - section;

            // Торцы входят в стенку, сохраняя просвет у малых ручек.
            double inset = Math.Min(parameters.WallThicknessH, opening) / 2;
            double axis = (parameters.BodyDiameterR / 2) - inset;
            var plane = _wrapper.GetHandlePlane(parameters.HandleOffsetS);
            var sketch = _wrapper.CreateSketch(plane);
            _wrapper.AddAxis(axis, -section, axis, section);
            _wrapper.AddCircle(axis + path, 0, section);
            _wrapper.FinishSketch();
            _wrapper.RevolveSketch(sketch, 180, isBase: false);
        }
    }
}
