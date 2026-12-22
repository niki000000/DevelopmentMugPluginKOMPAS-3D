namespace Core
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;

    /// <summary>
    /// Хранит размеры кружки в миллиметрах и проверяет их совместимость.
    /// </summary>
    public sealed class Parameters
    {
        /// <summary>Минимальная высота корпуса.</summary>
        public const double MinimumHeight = 70;

        /// <summary>Максимальная высота корпуса.</summary>
        public const double MaximumHeight = 200;

        /// <summary>Минимальная толщина стенок и дна.</summary>
        public const double MinimumWall = 4;

        /// <summary>Максимальная толщина стенок и дна.</summary>
        public const double MaximumWall = 10;

        /// <summary>Минимальный диаметр сечения ручки.</summary>
        public const double MinimumSection = 7;

        /// <summary>Максимальный диаметр сечения ручки.</summary>
        public const double MaximumSection = 15;

        /// <summary>Минимальный диаметр корпуса.</summary>
        public const double MinimumDiameter = 70;

        /// <summary>Максимальный диаметр корпуса.</summary>
        public const double MaximumDiameter = 150;

        /// <summary>Нижняя граница отношения N к L.</summary>
        private const double LowerRatio = 0.3;

        /// <summary>Верхняя граница отношения N к L.</summary>
        private const double UpperRatio = 0.9;

        /// <summary>Получает или задает высоту корпуса L.</summary>
        public double HeightL { get; set; } = 120;

        /// <summary>Получает или задает толщину стенок и дна H.</summary>
        public double WallThicknessH { get; set; } = 6;

        /// <summary>
        /// Получает или задает диаметр круглого сечения ручки M.
        /// </summary>
        public double HandleThicknessM { get; set; } = 10;

        /// <summary>Получает или задает наружный диаметр ручки N.</summary>
        public double HandleOuterDiameterN { get; set; } = 72;

        /// <summary>Получает или задает наружный диаметр корпуса R.</summary>
        public double BodyDiameterR { get; set; } = 90;

        /// <summary>Получает нижнюю границу L при заданном N.</summary>
        public double MinHeightL =>
            Math.Max(MinimumHeight, HandleOuterDiameterN / UpperRatio);

        /// <summary>Получает верхнюю границу L при заданном N.</summary>
        public double MaxHeightL =>
            Math.Min(MaximumHeight, HandleOuterDiameterN / LowerRatio);

        /// <summary>Получает нижнюю границу N по высоте.</summary>
        public double MinHandleOuterDiameterN => ScaleHeight(LowerRatio);

        /// <summary>Получает верхнюю границу N по высоте.</summary>
        public double MaxHandleOuterDiameterN => ScaleHeight(UpperRatio);

        /// <summary>
        /// Разбирает число без разделителей тысяч. Ошибка стирает прежнее
        /// значение.
        /// </summary>
        /// <param name="text">Содержимое поля с запятой или точкой.</param>
        /// <returns>Размер либо NaN при ошибке ввода.</returns>
        public static double ParseInput(string text)
        {
            const NumberStyles Styles =
                NumberStyles.AllowDecimalPoint
                | NumberStyles.AllowLeadingSign;

            double value;
            string input = (text ?? string.Empty).Trim().Replace(',', '.');
            var culture = CultureInfo.InvariantCulture;
            if (double.TryParse(input, Styles, culture, out value)
                && IsFinite(value))
            {
                return value;
            }

            return double.NaN;
        }

        /// <summary>
        /// Проверяет все пять полей без изменения их значений.
        /// </summary>
        /// <returns>
        /// Словарь ошибок по именам свойств или пустой словарь.
        /// </returns>
        public Dictionary<string, string> Validate()
        {
            var errors = new Dictionary<string, string>();
            CheckRange(
                errors,
                nameof(HeightL),
                "Высота кружки L",
                HeightL,
                MinimumHeight,
                MaximumHeight);
            CheckRange(
                errors,
                nameof(WallThicknessH),
                "Толщина стенок H",
                WallThicknessH,
                MinimumWall,
                MaximumWall);
            CheckRange(
                errors,
                nameof(HandleThicknessM),
                "Толщина ручки M",
                HandleThicknessM,
                MinimumSection,
                MaximumSection);
            CheckRange(
                errors,
                nameof(BodyDiameterR),
                "Диаметр кружки R",
                BodyDiameterR,
                MinimumDiameter,
                MaximumDiameter);

            if (!IsFinite(HandleOuterDiameterN))
            {
                const string Message =
                    "Наружный диаметр ручки N. Введите число в пределах " +
                    "от 0,3L до 0,9L и строго больше 2M.";
                errors.Add(nameof(HandleOuterDiameterN), Message);
                return errors;
            }

            CheckHandleHeight(errors);
            CheckHandleOpening(errors);
            return errors;
        }

        /// <summary>Отсеивает специальные значения типа double.</summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <returns>Признак конечного числа.</returns>
        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// Проверяет независимое ограничение с включёнными концами.
        /// </summary>
        /// <param name="errors">Накопленные ошибки.</param>
        /// <param name="key">Имя свойства.</param>
        /// <param name="label">Подпись размера.</param>
        /// <param name="value">Текущий размер.</param>
        /// <param name="minimum">Нижняя граница.</param>
        /// <param name="maximum">Верхняя граница.</param>
        private static void CheckRange(
            Dictionary<string, string> errors,
            string key,
            string label,
            double value,
            double minimum,
            double maximum)
        {
            string range = $"от {minimum} до {maximum} мм.";
            if (!IsFinite(value))
            {
                errors.Add(key, $"{label}. Введите число {range}");
            }
            else if (value < minimum || value > maximum)
            {
                string message =
                    $"{label}. Введено {value} мм, допустимо {range}";
                errors.Add(key, message);
            }
        }

        /// <summary>
        /// Сохраняет независимые причины в сообщении одного поля.
        /// </summary>
        /// <param name="errors">Накопленные ошибки.</param>
        /// <param name="key">Имя свойства.</param>
        /// <param name="message">Нарушенное ограничение.</param>
        private static void AddError(
            Dictionary<string, string> errors,
            string key,
            string message)
        {
            string previous;
            errors[key] = errors.TryGetValue(key, out previous)
                ? previous + Environment.NewLine + message
                : message;
        }

        /// <summary>
        /// Устраняет погрешность умножения на десятичную дробь.
        /// </summary>
        /// <param name="ratio">Доля высоты корпуса.</param>
        /// <returns>Граница наружного диаметра ручки.</returns>
        private double ScaleHeight(double ratio)
        {
            return Math.Round(HeightL * ratio, 12);
        }

        /// <summary>Связывает ошибки размеров L и N.</summary>
        /// <param name="errors">Накопленные ошибки.</param>
        private void CheckHandleHeight(Dictionary<string, string> errors)
        {
            if (!IsFinite(HeightL))
            {
                return;
            }

            if (HandleOuterDiameterN < MinHandleOuterDiameterN
                || HandleOuterDiameterN > MaxHandleOuterDiameterN)
            {
                string range = errors.ContainsKey(nameof(HeightL))
                    ? "Требуется 0,3L ≤ N ≤ 0,9L."
                    : $"Допустимо от {MinHandleOuterDiameterN} " +
                    $"до {MaxHandleOuterDiameterN} мм.";
                string message =
                    $"При L = {HeightL} мм введено " +
                    $"N = {HandleOuterDiameterN} мм. {range}";
                AddError(errors, nameof(HeightL), message);
                AddError(errors, nameof(HandleOuterDiameterN), message);
            }
        }

        /// <summary>
        /// Сохраняет строгое неравенство даже на границе N = 2M.
        /// </summary>
        /// <param name="errors">Накопленные ошибки.</param>
        private void CheckHandleOpening(Dictionary<string, string> errors)
        {
            if (!IsFinite(HandleThicknessM))
            {
                return;
            }

            if (HandleOuterDiameterN <= 2 * HandleThicknessM)
            {
                string message =
                    $"При M = {HandleThicknessM} мм введено " +
                    $"N = {HandleOuterDiameterN} мм. Для отверстия " +
                    $"нужно N > 2M, больше {2 * HandleThicknessM} мм.";
                AddError(errors, nameof(HandleThicknessM), message);
                AddError(errors, nameof(HandleOuterDiameterN), message);
            }
        }
    }
}
