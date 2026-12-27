namespace Model.Tests
{
    using System;
    using System.Collections.Generic;
    using Model;
    using NUnit.Framework;

    [TestFixture]
    public class SpeakerParametersTests
    {
        [Test]
        [Description(
            "Инициализация параметров по умолчанию без ошибок валидации")]
        public void DefaultParameters_AreValid()
        {
            SpeakerParameters parameters = new SpeakerParameters();
            parameters.CheckDependentParametersValue();

            Assert.That(parameters.Height, Is.EqualTo(320.0));
            Assert.That(parameters.Width, Is.EqualTo(200.0));
            Assert.That(parameters.Depth, Is.EqualTo(180.0));
            Assert.That(parameters.WallThickness, Is.EqualTo(10.0));
            Assert.That(parameters.LowerDiameter, Is.EqualTo(130.0));
            Assert.That(parameters.UpperDiameter, Is.EqualTo(70.0));
        }

        [Test]
        [Description(
            "Расчёт зависимых отступов B1, B2 и N2 по умолчанию")]
        public void CalculateOffsets_DefaultParameters_ReturnsExpectedValues()
        {
            SpeakerParameters parameters = new SpeakerParameters();

            Assert.That(parameters.SideOffsetB1, Is.EqualTo(35.0));
            Assert.That(parameters.SideOffsetB2, Is.EqualTo(65.0));
            Assert.That(parameters.TopOffsetN2, Is.EqualTo(90.0));
        }

        [Test]
        [Description(
            "Пересчёт динамических границ допустимых значений")]
        public void UpdateDynamicLimits_RecalculatesBoundsCorrectly()
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Height = 350.0,
                Width = 220.0,
                Depth = 190.0,
                WallThickness = 12.0,
                LowerDiameter = 140.0,
                UpperDiameter = 80.0
            };

            Assert.That(parameters.DynamicMinHeight, Is.EqualTo(280.0));
            Assert.That(parameters.DynamicMinWidth, Is.EqualTo(190.0));
            Assert.That(
                parameters.DynamicMaxLowerDiameter,
                Is.EqualTo(170.0));
            Assert.That(
                parameters.DynamicMaxUpperDiameter,
                Is.EqualTo(110.0));
        }

        [Test]
        [Description(
            "Ошибка при выходе высоты H за пределы 200–500 мм")]
        [TestCase(199.9, TestName = "Высота H ниже минимума (199.9 мм)")]
        [TestCase(500.1, TestName = "Высота H выше максимума (500.1 мм)")]
        public void ValidateHeight_OutOfRange_ReturnsError(double height)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Height = height
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе ширины W за пределы 150–300 мм")]
        [TestCase(149.9, TestName = "Ширина W ниже минимума (149.9 мм)")]
        [TestCase(300.1, TestName = "Ширина W выше максимума (300.1 мм)")]
        public void ValidateWidth_OutOfRange_ReturnsError(double width)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Width = width
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе глубины D за пределы 120–240 мм")]
        [TestCase(119.9, TestName = "Глубина D ниже минимума (119.9 мм)")]
        [TestCase(240.1, TestName = "Глубина D выше максимума (240.1 мм)")]
        public void ValidateDepth_OutOfRange_ReturnsError(double depth)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Depth = depth
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе толщины стенок T за пределы 5–15 мм")]
        [TestCase(4.9, TestName = "Толщина T ниже минимума (4.9 мм)")]
        [TestCase(15.1, TestName = "Толщина T выше максимума (15.1 мм)")]
        public void ValidateWallThickness_OutOfRange_ReturnsError(
            double thickness)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                WallThickness = thickness
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе диаметра D1 за пределы 100–250 мм")]
        [TestCase(99.9, TestName = "Диаметр D1 ниже минимума (99.9 мм)")]
        [TestCase(250.1, TestName = "Диаметр D1 выше максимума (250.1 мм)")]
        public void ValidateLowerDiameter_OutOfRange_ReturnsError(double d1)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                LowerDiameter = d1
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе диаметра D2 за пределы 40–190 мм")]
        [TestCase(39.9, TestName = "Диаметр D2 ниже минимума (39.9 мм)")]
        [TestCase(190.1, TestName = "Диаметр D2 выше максимума (190.1 мм)")]
        public void ValidateUpperDiameter_OutOfRange_ReturnsError(double d2)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                UpperDiameter = d2
            };
            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка собираемости по ширине при отступе B1 меньше 25 мм")]
        [TestCase(
            160.0,
            120.0,
            TestName = "Положительный отступ B1 меньше 25 мм (20 мм)")]
        [TestCase(
            150.0,
            200.0,
            TestName = "Отрицательный отступ B1 (-25 мм)")]
        public void ValidateSideOffsetB1_BelowMinimum_ReturnsError(
            double width,
            double d1)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Width = width,
                LowerDiameter = d1
            };

            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка собираемости по ширине при отступе B2 меньше 55 мм")]
        [TestCase(
            160.0,
            60.0,
            TestName = "Положительный отступ B2 меньше 55 мм (50 мм)")]
        [TestCase(
            150.0,
            180.0,
            TestName = "Отрицательный отступ B2 (-15 мм)")]
        public void ValidateSideOffsetB2_BelowMinimum_ReturnsError(
            double width,
            double d2)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Width = width,
                UpperDiameter = d2
            };

            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка собираемости по высоте при отступе N2 меньше 30 мм")]
        [TestCase(
            220.0,
            120.0,
            60.0,
            TestName = "Положительный отступ N2 меньше 30 мм (10 мм)")]
        [TestCase(
            200.0,
            200.0,
            180.0,
            TestName = "Отрицательный отступ N2 (-210 мм)")]
        public void ValidateTopOffsetN2_BelowMinimum_ReturnsError(
            double height,
            double d1,
            double d2)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Height = height,
                LowerDiameter = d1,
                UpperDiameter = d2
            };

            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Выброс ArgumentException при проверке некорректных параметров")]
        public void CheckDependentParametersValue_Invalid_ThrowsException()
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Height = 600.0
            };

            Assert.Throws<ArgumentException>(
                () => parameters.CheckDependentParametersValue());
        }

        [Test]
        [Description(
            "Ошибка при выходе радиуса скругления за пределы 2–10 мм")]
        [TestCase(1.9, TestName = "Радиус скругления ниже минимума (1.9 мм)")]
        [TestCase(10.1, TestName = "Радиус скругления выше максимума (10.1 мм)")]
        public void ValidateFilletRadius_OutOfRange_ReturnsError(double radius)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                IsFilletEnabled = true,
                FilletRadius = radius
            };

            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

        [Test]
        [Description(
            "Ошибка при выходе высоты ножек за пределы 2–7 мм")]
        [TestCase(1.9, TestName = "Высота ножек ниже минимума (1.9 мм)")]
        [TestCase(7.1, TestName = "Высота ножек выше максимума (7.1 мм)")]
        public void ValidateLegHeight_OutOfRange_ReturnsError(double height)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                IsLegsEnabled = true,
                LegHeight = height
            };

            List<string> errors = parameters.ValidateAll();
            Assert.That(errors.Count, Is.GreaterThan(0));
        }

    }
}