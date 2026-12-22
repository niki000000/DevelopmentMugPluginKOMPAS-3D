namespace Core.Tests
{
    using System;
    using Xunit;

    /// <summary>
    /// Проверяет ввод, ограничения размеров и их взаимозависимости.
    /// </summary>
    public sealed class ParametersTests
    {
        /// <summary>
        /// Сверяет исходные размеры с рисунком 3.2 проекта.
        /// </summary>
        [Fact]
        public void DefaultsMatchDrawing()
        {
            var values = new Parameters();
            Assert.Equal(120, values.HeightL);
            Assert.Equal(6, values.WallThicknessH);
            Assert.Equal(10, values.HandleThicknessM);
            Assert.Equal(72, values.HandleOuterDiameterN);
            Assert.Equal(90, values.BodyDiameterR);
            Assert.Empty(values.Validate());
        }

        /// <summary>
        /// Проверяет границы высоты и ограничение абсолютным диапазоном.
        /// </summary>
        /// <param name="handle">Диаметр ручки.</param>
        /// <param name="lower">Ожидаемый минимум.</param>
        /// <param name="upper">Ожидаемый максимум.</param>
        [Theory]
        [InlineData(21, 70, 70)]
        [InlineData(36, 70, 120)]
        [InlineData(72, 80, 200)]
        [InlineData(95, 105.55555555555556, 200)]
        [InlineData(180, 200, 200)]
        public void HeightLimitsFollowHandle(
            double handle,
            double lower,
            double upper)
        {
            var values = new Parameters { HandleOuterDiameterN = handle };
            Assert.Equal(lower, values.MinHeightL, 10);
            Assert.Equal(upper, values.MaxHeightL, 10);
        }

        /// <summary>
        /// Проверяет пустое пересечение допустимых диапазонов.
        /// </summary>
        /// <param name="handle">Недостижимый диаметр.</param>
        [Theory]
        [InlineData(20.999)]
        [InlineData(180.001)]
        public void ImpossibleDiameterHasNoValidHeight(double handle)
        {
            var values = new Parameters { HandleOuterDiameterN = handle };
            Assert.True(values.MinHeightL > values.MaxHeightL);
            Assert.Contains(nameof(Parameters.HeightL), values.Validate());
        }

        /// <summary>
        /// Проверяет обе включённые границы N, включая дробные значения.
        /// </summary>
        /// <param name="height">Высота.</param>
        /// <param name="lower">Нижняя граница N.</param>
        /// <param name="upper">Верхняя граница N.</param>
        [Theory]
        [InlineData(70, 21, 63)]
        [InlineData(100, 30, 90)]
        [InlineData(111.1, 33.33, 99.99)]
        [InlineData(120, 36, 108)]
        [InlineData(200, 60, 180)]
        public void BothDiameterLimitsAreInclusive(
            double height,
            double lower,
            double upper)
        {
            var values = new Parameters { HeightL = height };
            Assert.Equal(lower, values.MinHandleOuterDiameterN);
            Assert.Equal(upper, values.MaxHandleOuterDiameterN);
            values.HandleOuterDiameterN = lower;
            Assert.Empty(values.Validate());
            values.HandleOuterDiameterN = upper;
            Assert.Empty(values.Validate());
        }

        /// <summary>
        /// Проверяет допустимые наборы на краях размерной области.
        /// </summary>
        /// <param name="height">Размер L.</param>
        /// <param name="wall">Размер H.</param>
        /// <param name="section">Размер M.</param>
        /// <param name="handle">Размер N.</param>
        /// <param name="diameter">Размер R.</param>
        [Theory]
        [InlineData(70, 4, 7, 21, 70)]
        [InlineData(200, 10, 15, 180, 150)]
        [InlineData(100, 4.5, 15, 30.001, 72.7)]
        [InlineData(120.5, 9.99, 14.999, 55.55, 120.5)]
        public void ValidSizesPass(
            double height,
            double wall,
            double section,
            double handle,
            double diameter)
        {
            var values = new Parameters
            {
                HeightL = height,
                WallThicknessH = wall,
                HandleThicknessM = section,
                HandleOuterDiameterN = handle,
                BodyDiameterR = diameter,
            };
            Assert.Empty(values.Validate());
        }

        /// <summary>
        /// Проверяет имена свойств и непустые описания одиночных ошибок.
        /// </summary>
        /// <param name="key">Имя свойства Parameters.</param>
        /// <param name="value">Недопустимый размер.</param>
        [Theory]
        [InlineData(nameof(Parameters.HeightL), 69.999)]
        [InlineData(nameof(Parameters.HeightL), 200.001)]
        [InlineData(nameof(Parameters.WallThicknessH), 3.999)]
        [InlineData(nameof(Parameters.WallThicknessH), 10.001)]
        [InlineData(nameof(Parameters.HandleThicknessM), 6.999)]
        [InlineData(nameof(Parameters.HandleThicknessM), 15.001)]
        [InlineData(nameof(Parameters.BodyDiameterR), 69.999)]
        [InlineData(nameof(Parameters.BodyDiameterR), 150.001)]
        [InlineData(nameof(Parameters.HeightL), double.NaN)]
        [InlineData(
            nameof(Parameters.WallThicknessH),
            double.PositiveInfinity)]
        [InlineData(
            nameof(Parameters.HandleThicknessM),
            double.NegativeInfinity)]
        [InlineData(nameof(Parameters.HandleOuterDiameterN), double.NaN)]
        [InlineData(
            nameof(Parameters.HandleOuterDiameterN),
            double.PositiveInfinity)]
        [InlineData(nameof(Parameters.BodyDiameterR), double.NaN)]
        public void InvalidSingleSizeIsIdentified(string key, double value)
        {
            var values = new Parameters();
            if (key == nameof(Parameters.HeightL)
                && value < Parameters.MinimumHeight)
            {
                values.HandleOuterDiameterN = 50;
            }

            typeof(Parameters).GetProperty(key).SetValue(values, value);
            var errors = values.Validate();
            Assert.Equal(key, Assert.Single(errors).Key);
            Assert.NotEmpty(errors[key]);
        }

        /// <summary>
        /// Проверяет обе подсветки и сохранность ввода при ошибке L и N.
        /// </summary>
        /// <param name="handle">
        /// Диаметр за пределами допустимых значений.
        /// </param>
        [Theory]
        [InlineData(29.999)]
        [InlineData(90.001)]
        [InlineData(95)]
        public void InvalidRatioMarksBothFields(double handle)
        {
            var values = new Parameters
            {
                HeightL = 100,
                HandleOuterDiameterN = handle,
            };
            var errors = values.Validate();
            Assert.Equal(2, errors.Keys.Count);
            string message = errors[nameof(Parameters.HeightL)];
            Assert.Equal(
                message,
                errors[nameof(Parameters.HandleOuterDiameterN)]);
            Assert.Contains("от 30 до 90", message);
            Assert.Equal(100, values.HeightL);
            Assert.Equal(handle, values.HandleOuterDiameterN);
        }

        /// <summary>Проверяет строгую границу диаметра отверстия.</summary>
        /// <param name="diameter">Размер N.</param>
        [Theory]
        [InlineData(29.999)]
        [InlineData(30)]
        public void ClosedOpeningMarksSectionAndHandle(double diameter)
        {
            var values = new Parameters
            {
                HeightL = 90,
                HandleThicknessM = 15,
                HandleOuterDiameterN = diameter,
            };
            var errors = values.Validate();
            Assert.Equal(2, errors.Keys.Count);
            Assert.Contains(
                "N > 2M",
                errors[nameof(Parameters.HandleThicknessM)]);
            Assert.Contains(
                "30",
                errors[nameof(Parameters.HandleOuterDiameterN)]);
        }

        /// <summary>
        /// Сохраняет обе причины при одновременном нарушении условий.
        /// </summary>
        [Fact]
        public void BothDependenciesMayFailTogether()
        {
            var values = new Parameters { HandleOuterDiameterN = 18 };
            var errors = values.Validate();
            Assert.Equal(3, errors.Keys.Count);
            Assert.Contains(
                "от 36 до 108",
                errors[nameof(Parameters.HeightL)]);
            Assert.Contains(
                "N > 2M",
                errors[nameof(Parameters.HandleThicknessM)]);
            Assert.Contains(nameof(Parameters.HandleOuterDiameterN), errors);
            values.HandleOuterDiameterN = 72;
            Assert.Empty(values.Validate());
        }

        /// <summary>
        /// Сохраняет сообщения об абсолютных и парных ограничениях.
        /// </summary>
        [Fact]
        public void OutOfRangeSizesStillParticipateInDependencies()
        {
            var values = new Parameters
            {
                HeightL = 69,
                HandleThicknessM = 40,
                HandleOuterDiameterN = 72,
            };
            var errors = values.Validate();
            Assert.Equal(3, errors.Keys.Count);
            Assert.Contains(
                "от 70 до 200",
                errors[nameof(Parameters.HeightL)]);
            Assert.Contains(
                "от 7 до 15",
                errors[nameof(Parameters.HandleThicknessM)]);
            string combined = errors[nameof(Parameters.HandleOuterDiameterN)];
            Assert.Contains("0,3L", combined);
            Assert.Contains("N > 2M", combined);
        }

        /// <summary>Одновременно собирает ошибки всех полей.</summary>
        [Fact]
        public void MissingValuesDoNotReuseDefaults()
        {
            var values = new Parameters
            {
                HeightL = Parameters.ParseInput(null),
                WallThicknessH = Parameters.ParseInput(string.Empty),
                HandleThicknessM = Parameters.ParseInput("abc"),
                HandleOuterDiameterN = Parameters.ParseInput(" "),
                BodyDiameterR = Parameters.ParseInput("-"),
            };
            Assert.Equal(5, values.Validate().Keys.Count);
            Assert.True(double.IsNaN(values.MinHeightL));
            Assert.True(double.IsNaN(values.MaxHeightL));
            Assert.True(double.IsNaN(values.MinHandleOuterDiameterN));
            Assert.True(double.IsNaN(values.MaxHandleOuterDiameterN));
        }

        /// <summary>
        /// Проверяет ввод без зависимости от языка Windows.
        /// </summary>
        /// <param name="text">Текст в поле.</param>
        /// <param name="expected">Числовой результат.</param>
        [Theory]
        [InlineData("120", 120)]
        [InlineData("  70,5 ", 70.5)]
        [InlineData("7.5", 7.5)]
        [InlineData("+10", 10)]
        [InlineData("-2,5", -2.5)]
        [InlineData("0", 0)]
        public void DecimalSeparatorsAreAccepted(string text, double expected)
        {
            Assert.Equal(expected, Parameters.ParseInput(text));
        }

        /// <summary>
        /// Не допускает ошибочный текст, специальные числа и единицы.
        /// </summary>
        /// <param name="text">Текст, не задающий размер.</param>
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        [InlineData("NaN")]
        [InlineData("Infinity")]
        [InlineData("-Infinity")]
        [InlineData("6,2.1")]
        [InlineData("6 500")]
        [InlineData("6 мм")]
        [InlineData("1e2")]
        [InlineData("-.")]
        public void InvalidInputClearsValue(string text)
        {
            Assert.True(double.IsNaN(Parameters.ParseInput(text)));
        }
    }
}
