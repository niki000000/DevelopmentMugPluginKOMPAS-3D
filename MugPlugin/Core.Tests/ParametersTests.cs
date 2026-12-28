namespace Core.Tests
{
    using System;
    using NUnit.Framework;

    //TODO: В модульных тестах не надо ставить XML комментарии, т.к. его части отдельно не вызываются, комментарии ставятся только к общим вызываемым частям (константам, например). Для самих тестов достаточно TestName.
    /// <summary>
    /// Проверяет ввод, ограничения размеров и их взаимозависимости.
    /// </summary>
    [TestFixture]
    public sealed class ParametersTests
    {
        /// <summary>
        /// Сверяет исходные размеры с рисунком 3.2 проекта.
        /// </summary>
        [Test]
        public void DefaultsMatchDrawing()
        {
            var values = new Parameters();
            Assert.That(values.HeightL, Is.EqualTo(120));
            Assert.That(values.WallThicknessH, Is.EqualTo(6));
            Assert.That(values.HandleThicknessM, Is.EqualTo(10));
            Assert.That(values.HandleOuterDiameterN, Is.EqualTo(72));
            Assert.That(values.BodyDiameterR, Is.EqualTo(90));
            Assert.That(values.BottomThicknessB, Is.EqualTo(6));
            Assert.That(values.HandleOffsetS, Is.Zero);
            Assert.That(values.MaxHandleOffsetS, Is.EqualTo(24));
            Assert.That(values.InnerBottomZ, Is.EqualTo(-54));
            Assert.That(values.InnerRadius, Is.EqualTo(39));
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет границы высоты и ограничение абсолютным диапазоном.
        /// </summary>
        /// <param name="handle">Диаметр ручки.</param>
        /// <param name="lower">Ожидаемый минимум.</param>
        /// <param name="upper">Ожидаемый максимум.</param>
        [TestCase(21, 70, 70)]
        [TestCase(36, 70, 120)]
        [TestCase(72, 80, 200)]
        [TestCase(95, 105.55555555555556, 200)]
        [TestCase(180, 200, 200)]
        public void HeightLimitsFollowHandle(
            double handle,
            double lower,
            double upper)
        {
            var values = new Parameters { HandleOuterDiameterN = handle };
            Assert.That(values.MinHeightL, Is.EqualTo(lower).Within(1e-10));
            Assert.That(values.MaxHeightL, Is.EqualTo(upper).Within(1e-10));
        }

        /// <summary>
        /// Проверяет пустое пересечение допустимых диапазонов.
        /// </summary>
        /// <param name="handle">Недостижимый диаметр.</param>
        [TestCase(20.999)]
        [TestCase(180.001)]
        public void ImpossibleDiameterHasNoValidHeight(double handle)
        {
            var values = new Parameters { HandleOuterDiameterN = handle };
            Assert.That(values.MinHeightL, Is.GreaterThan(values.MaxHeightL));
            Assert.That(
                values.Validate(),
                Does.ContainKey(nameof(Parameters.HeightL)));
        }

        /// <summary>
        /// Проверяет обе включённые границы N, включая дробные значения.
        /// </summary>
        /// <param name="height">Высота.</param>
        /// <param name="lower">Нижняя граница N.</param>
        /// <param name="upper">Верхняя граница N.</param>
        [TestCase(70, 21, 63)]
        [TestCase(100, 30, 90)]
        [TestCase(111.1, 33.33, 99.99)]
        [TestCase(120, 36, 108)]
        [TestCase(200, 60, 180)]
        public void BothDiameterLimitsAreInclusive(
            double height,
            double lower,
            double upper)
        {
            var values = new Parameters { HeightL = height };
            Assert.That(values.MinHandleOuterDiameterN, Is.EqualTo(lower));
            Assert.That(values.MaxHandleOuterDiameterN, Is.EqualTo(upper));
            values.HandleOuterDiameterN = lower;
            Assert.That(values.Validate(), Is.Empty);
            values.HandleOuterDiameterN = upper;
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет допустимые наборы на краях размерной области.
        /// </summary>
        /// <param name="height">Размер L.</param>
        /// <param name="wall">Размер H.</param>
        /// <param name="section">Размер M.</param>
        /// <param name="handle">Размер N.</param>
        /// <param name="diameter">Размер R.</param>
        [TestCase(70, 4, 7, 21, 70)]
        [TestCase(200, 10, 15, 180, 150)]
        [TestCase(100, 4.5, 15, 30.001, 72.7)]
        [TestCase(120.5, 9.99, 14.999, 55.55, 120.5)]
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
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет имена свойств и непустые описания одиночных ошибок.
        /// </summary>
        /// <param name="key">Имя свойства Parameters.</param>
        /// <param name="value">Недопустимый размер.</param>
        [TestCase(nameof(Parameters.HeightL), 69.999)]
        [TestCase(nameof(Parameters.HeightL), 200.001)]
        [TestCase(nameof(Parameters.WallThicknessH), 3.999)]
        [TestCase(nameof(Parameters.WallThicknessH), 10.001)]
        [TestCase(nameof(Parameters.HandleThicknessM), 6.999)]
        [TestCase(nameof(Parameters.HandleThicknessM), 15.001)]
        [TestCase(nameof(Parameters.BodyDiameterR), 69.999)]
        [TestCase(nameof(Parameters.BodyDiameterR), 150.001)]
        [TestCase(nameof(Parameters.HeightL), double.NaN)]
        [TestCase(
            nameof(Parameters.WallThicknessH),
            double.PositiveInfinity)]
        [TestCase(
            nameof(Parameters.HandleThicknessM),
            double.NegativeInfinity)]
        [TestCase(nameof(Parameters.HandleOuterDiameterN), double.NaN)]
        [TestCase(
            nameof(Parameters.HandleOuterDiameterN),
            double.PositiveInfinity)]
        [TestCase(nameof(Parameters.BodyDiameterR), double.NaN)]
        [TestCase(nameof(Parameters.BottomThicknessB), 3.999)]
        [TestCase(nameof(Parameters.BottomThicknessB), 10.001)]
        [TestCase(nameof(Parameters.BottomThicknessB), double.NaN)]
        [TestCase(
            nameof(Parameters.BottomThicknessB),
            double.PositiveInfinity)]
        [TestCase(nameof(Parameters.HandleOffsetS), double.NaN)]
        [TestCase(nameof(Parameters.HandleOffsetS), double.NegativeInfinity)]
        [TestCase(nameof(Parameters.HandleOffsetS), double.PositiveInfinity)]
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
            Assert.That(errors.Keys, Is.EquivalentTo(new[] { key }));
            Assert.That(errors[key], Is.Not.Empty);
            if (key == nameof(Parameters.HandleOffsetS))
            {
                Assert.That(errors[key], Does.Contain("от -24 до 24"));
            }
        }

        /// <summary>
        /// Проверяет обе подсветки и сохранность ввода при ошибке L и N.
        /// </summary>
        /// <param name="handle">
        /// Диаметр за пределами допустимых значений.
        /// </param>
        [TestCase(29.999)]
        [TestCase(90.001)]
        [TestCase(95)]
        public void InvalidRatioMarksBothFields(double handle)
        {
            var values = new Parameters
            {
                HeightL = 100,
                HandleOuterDiameterN = handle,
            };
            var errors = values.Validate();
            Assert.That(errors.Keys.Count, Is.EqualTo(2));
            string message = errors[nameof(Parameters.HeightL)];
            Assert.That(
                errors[nameof(Parameters.HandleOuterDiameterN)],
                Is.EqualTo(message));
            Assert.That(message, Does.Contain("от 30 до 90"));
            Assert.That(values.HeightL, Is.EqualTo(100));
            Assert.That(values.HandleOuterDiameterN, Is.EqualTo(handle));
        }

        /// <summary>Проверяет строгую границу диаметра отверстия.</summary>
        /// <param name="diameter">Размер N.</param>
        [TestCase(29.999)]
        [TestCase(30)]
        public void ClosedOpeningMarksSectionAndHandle(double diameter)
        {
            var values = new Parameters
            {
                HeightL = 90,
                HandleThicknessM = 15,
                HandleOuterDiameterN = diameter,
            };
            var errors = values.Validate();
            Assert.That(errors.Keys.Count, Is.EqualTo(2));
            Assert.That(
                errors[nameof(Parameters.HandleThicknessM)],
                Does.Contain("N > 2M"));
            Assert.That(
                errors[nameof(Parameters.HandleOuterDiameterN)],
                Does.Contain("30"));
        }

        /// <summary>
        /// Сохраняет обе причины при одновременном нарушении условий.
        /// </summary>
        [Test]
        public void BothDependenciesMayFailTogether()
        {
            var values = new Parameters { HandleOuterDiameterN = 18 };
            var errors = values.Validate();
            Assert.That(errors.Keys.Count, Is.EqualTo(3));
            Assert.That(
                errors[nameof(Parameters.HeightL)],
                Does.Contain("от 36 до 108"));
            Assert.That(
                errors[nameof(Parameters.HandleThicknessM)],
                Does.Contain("N > 2M"));
            Assert.That(
                errors,
                Does.ContainKey(nameof(Parameters.HandleOuterDiameterN)));
            values.HandleOuterDiameterN = 72;
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>
        /// Сохраняет сообщения об абсолютных и парных ограничениях.
        /// </summary>
        [Test]
        public void OutOfRangeSizesStillParticipateInDependencies()
        {
            var values = new Parameters
            {
                HeightL = 69,
                HandleThicknessM = 40,
                HandleOuterDiameterN = 72,
            };
            var errors = values.Validate();
            Assert.That(errors.Keys.Count, Is.EqualTo(3));
            Assert.That(
                errors[nameof(Parameters.HeightL)],
                Does.Contain("от 70 до 200"));
            Assert.That(
                errors[nameof(Parameters.HandleThicknessM)],
                Does.Contain("от 7 до 15"));
            string combined = errors[nameof(Parameters.HandleOuterDiameterN)];
            Assert.That(combined, Does.Contain("0,3L"));
            Assert.That(combined, Does.Contain("N > 2M"));
        }

        /// <summary>Одновременно собирает ошибки всех полей.</summary>
        [Test]
        public void MissingValuesDoNotReuseDefaults()
        {
            var values = new Parameters
            {
                HeightL = Parameters.ParseInput(null),
                WallThicknessH = Parameters.ParseInput(string.Empty),
                HandleThicknessM = Parameters.ParseInput("abc"),
                HandleOuterDiameterN = Parameters.ParseInput(" "),
                BodyDiameterR = Parameters.ParseInput("-"),
                BottomThicknessB = Parameters.ParseInput(string.Empty),
                HandleOffsetS = Parameters.ParseInput(null),
            };
            Assert.That(values.Validate().Keys.Count, Is.EqualTo(7));
            Assert.That(values.MinHeightL, Is.NaN);
            Assert.That(values.MaxHeightL, Is.NaN);
            Assert.That(values.MinHandleOuterDiameterN, Is.NaN);
            Assert.That(values.MaxHandleOuterDiameterN, Is.NaN);
            Assert.That(values.MaxHandleOffsetS, Is.NaN);
        }

        /// <summary>
        /// Проверяет ввод без зависимости от языка Windows.
        /// </summary>
        /// <param name="text">Текст в поле.</param>
        /// <param name="expected">Числовой результат.</param>
        [TestCase("120", 120)]
        [TestCase("  70,5 ", 70.5)]
        [TestCase("7.5", 7.5)]
        [TestCase("+10", 10)]
        [TestCase("-2,5", -2.5)]
        [TestCase("0", 0)]
        public void DecimalSeparatorsAreAccepted(string text, double expected)
        {
            Assert.That(Parameters.ParseInput(text), Is.EqualTo(expected));
        }

        /// <summary>
        /// Не допускает ошибочный текст, специальные числа и единицы.
        /// </summary>
        /// <param name="text">Текст, не задающий размер.</param>
        [TestCase(null)]
        [TestCase("")]
        [TestCase("  ")]
        [TestCase("NaN")]
        [TestCase("Infinity")]
        [TestCase("-Infinity")]
        [TestCase("6,2.1")]
        [TestCase("6 500")]
        [TestCase("6 мм")]
        [TestCase("1e2")]
        [TestCase("-.")]
        public void InvalidInputClearsValue(string text)
        {
            Assert.That(Parameters.ParseInput(text), Is.NaN);
        }

        /// <summary>Проверяет независимость дна от боковой стенки.</summary>
        /// <param name="wall">Толщина стенки.</param>
        /// <param name="bottom">Толщина дна.</param>
        [TestCase(4, 10)]
        [TestCase(10, 4)]
        [TestCase(4, 4)]
        [TestCase(10, 10)]
        [TestCase(7.5, 5.25)]
        public void BottomAndWallHaveIndependentSizes(
            double wall,
            double bottom)
        {
            var values = new Parameters
            {
                HeightL = 140,
                BodyDiameterR = 100,
                WallThicknessH = wall,
                BottomThicknessB = bottom,
            };
            Assert.That(values.Validate(), Is.Empty);
            Assert.That(values.InnerBottomZ, Is.EqualTo(bottom - 70));
            Assert.That(values.InnerRadius, Is.EqualTo(50 - wall));
            values.WallThicknessH = 6;
            Assert.That(values.InnerBottomZ, Is.EqualTo(bottom - 70));
            values.BottomThicknessB = 9;
            Assert.That(values.InnerRadius, Is.EqualTo(44));
        }

        /// <summary>Проверяет границы смещения в обе стороны.</summary>
        /// <param name="height">Высота корпуса.</param>
        /// <param name="diameter">Диаметр ручки.</param>
        /// <param name="limit">Расстояние от середины до предела.</param>
        [TestCase(70, 21, 24.5)]
        [TestCase(70, 63, 3.5)]
        [TestCase(120, 72, 24)]
        [TestCase(111.1, 99.99, 5.555)]
        [TestCase(200, 180, 10)]
        [TestCase(200, 60, 70)]
        public void BothOffsetLimitsAreInclusive(
            double height,
            double diameter,
            double limit)
        {
            var values = new Parameters
            {
                HeightL = height,
                HandleOuterDiameterN = diameter,
                HandleOffsetS = limit,
            };
            Assert.That(values.MaxHandleOffsetS, Is.EqualTo(limit));
            Assert.That(values.Validate(), Is.Empty);
            values.HandleOffsetS = -limit;
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>Проверяет обе границы и сохранение ввода.</summary>
        /// <param name="offset">Смещение ручки за пределы корпуса.</param>
        [TestCase(-24.001)]
        [TestCase(24.001)]
        [TestCase(1000)]
        public void OffsetOutsideBodyIsRejected(double offset)
        {
            var values = new Parameters { HandleOffsetS = offset };
            var errors = values.Validate();
            Assert.That(errors, Has.Count.EqualTo(1));
            string message = errors[nameof(Parameters.HandleOffsetS)];
            Assert.That(message, Does.Contain("от -24 до 24"));
            Assert.That(values.HandleOffsetS, Is.EqualTo(offset));
        }

        /// <summary>Проверяет пересчёт ограничений в обе стороны.</summary>
        /// <param name="offset">Смещение относительно середины.</param>
        [TestCase(20)]
        [TestCase(-20)]
        public void OffsetChangesAvailableHeightAndDiameter(double offset)
        {
            var values = new Parameters { HandleOffsetS = offset };
            Assert.That(values.MinHeightL, Is.EqualTo(112));
            Assert.That(values.MaxHandleOuterDiameterN, Is.EqualTo(80));
            Assert.That(values.Validate(), Is.Empty);
            values.HeightL = 110;
            Assert.That(values.MaxHandleOffsetS, Is.EqualTo(19));
            Assert.That(
                values.Validate(),
                Does.ContainKey(nameof(Parameters.HandleOffsetS)));
            values.HandleOuterDiameterN = 70;
            Assert.That(values.MaxHandleOffsetS, Is.EqualTo(20));
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>
        /// Проверяет одновременные ошибки новых полей и их исправление.
        /// </summary>
        [Test]
        public void InvalidBottomDoesNotHideOffsetError()
        {
            var values = new Parameters
            {
                BottomThicknessB = 0,
                HandleOffsetS = 25,
            };
            var errors = values.Validate();
            Assert.That(errors, Has.Count.EqualTo(2));
            Assert.That(
                errors[nameof(Parameters.BottomThicknessB)],
                Does.Contain("от 4 до 10"));
            Assert.That(
                errors,
                Does.ContainKey(nameof(Parameters.HandleOffsetS)));
            values.HandleOffsetS = 0;
            Assert.That(values.Validate(), Has.Count.EqualTo(1));
            values.BottomThicknessB = 4;
            Assert.That(values.Validate(), Is.Empty);
        }

        /// <summary>Проверяет крайние конфигурации кружки.</summary>
        /// <param name="maximum">Признак максимального набора.</param>
        [TestCase(false)]
        [TestCase(true)]
        public void ExtremeMugsFitTheirBodies(bool maximum)
        {
            var values = new Parameters
            {
                HeightL = maximum ? 200 : 70,
                WallThicknessH = maximum ? 10 : 4,
                HandleThicknessM = maximum ? 15 : 7,
                HandleOuterDiameterN = maximum ? 180 : 21,
                BodyDiameterR = maximum ? 150 : 70,
                BottomThicknessB = maximum ? 10 : 4,
                HandleOffsetS = maximum ? 10 : -24.5,
            };
            Assert.That(values.Validate(), Is.Empty);
            Assert.That(values.InnerBottomZ, Is.EqualTo(maximum ? -90 : -31));
            Assert.That(values.InnerRadius, Is.EqualTo(maximum ? 65 : 31));
        }
    }
}
