namespace Model.Tests
{
    using System;
    using System.Collections.Generic;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Model;

    /// <summary>
    /// Модульные тесты для проверки бизнес-логики, расчёта отступов
    /// и валидации ограничений класса <see cref="SpeakerParameters"/>.
    /// </summary>
    [TestClass]
    public class SpeakerParametersTests
    {
        /// <summary>
        /// Проверяет, что конструктор по умолчанию инициализирует модель
        /// корректными базовыми размерами без ошибок валидации.
        /// </summary>
        [TestMethod]
        public void DefaultParameters_AreValid()
        {
            SpeakerParameters parameters = new SpeakerParameters();
            parameters.CheckDependentParametersValue();

            Assert.AreEqual(320.0, parameters.Height);
            Assert.AreEqual(200.0, parameters.Width);
            Assert.AreEqual(180.0, parameters.Depth);
            Assert.AreEqual(10.0, parameters.WallThickness);
            Assert.AreEqual(130.0, parameters.LowerDiameter);
            Assert.AreEqual(70.0, parameters.UpperDiameter);
        }

        /// <summary>
        /// Проверяет точность вычисления зависимых отступов B1, B2 и N2
        /// при стандартных параметрах корпуса и динамиков.
        /// </summary>
        [TestMethod]
        public void CalculateOffsets_DefaultParameters_ReturnsExpectedValues()
        {
            SpeakerParameters parameters = new SpeakerParameters();

            Assert.AreEqual(35.0, parameters.SideOffsetB1);
            Assert.AreEqual(65.0, parameters.SideOffsetB2);
            Assert.AreEqual(90.0, parameters.TopOffsetN2);
        }

        /// <summary>
        /// Проверяет пересчёт динамических границ допустимых значений
        /// при изменении основных геометрических параметров.
        /// </summary>
        [TestMethod]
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

            Assert.AreEqual(280.0, parameters.DynamicMinHeight);
            Assert.AreEqual(190.0, parameters.DynamicMinWidth);
            Assert.AreEqual(170.0, parameters.DynamicMaxLowerDiameter);
            Assert.AreEqual(110.0, parameters.DynamicMaxUpperDiameter);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе высоты корпуса H
        /// за нижнюю и верхнюю границы допустимого диапазона (200–500 мм).
        /// </summary>
        /// <param name="height">Тестируемое значение высоты корпуса H, мм.</param>
        [DataTestMethod]
        [DataRow(199.9)]
        [DataRow(500.1)]
        public void ValidateHeight_OutOfRange_ReturnsError(double height)
        {
            SpeakerParameters parameters = new SpeakerParameters { Height = height };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе ширины корпуса W
        /// за нижнюю и верхнюю границы допустимого диапазона (150–300 мм).
        /// </summary>
        /// <param name="width">Тестируемое значение ширины корпуса W, мм.</param>
        [DataTestMethod]
        [DataRow(149.9)]
        [DataRow(300.1)]
        public void ValidateWidth_OutOfRange_ReturnsError(double width)
        {
            SpeakerParameters parameters = new SpeakerParameters { Width = width };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе глубины корпуса D
        /// за нижнюю и верхнюю границы допустимого диапазона (120–240 мм).
        /// </summary>
        /// <param name="depth">Тестируемое значение глубины корпуса D, мм.</param>
        [DataTestMethod]
        [DataRow(119.9)]
        [DataRow(240.1)]
        public void ValidateDepth_OutOfRange_ReturnsError(double depth)
        {
            SpeakerParameters parameters = new SpeakerParameters { Depth = depth };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе толщины стенок T
        /// за нижнюю и верхнюю границы допустимого диапазона (5–15 мм).
        /// </summary>
        /// <param name="thickness">Тестируемое значение толщины стенки T, мм.</param>
        [DataTestMethod]
        [DataRow(4.9)]
        [DataRow(15.1)]
        public void ValidateWallThickness_OutOfRange_ReturnsError(double thickness)
        {
            SpeakerParameters parameters = new SpeakerParameters { WallThickness = thickness };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе диаметра нижнего динамика D1
        /// за границы допустимого диапазона (100–250 мм).
        /// </summary>
        /// <param name="d1">Тестируемое значение диаметра нижнего динамика D1, мм.</param>
        [DataTestMethod]
        [DataRow(99.9)]
        [DataRow(250.1)]
        public void ValidateLowerDiameter_OutOfRange_ReturnsError(double d1)
        {
            SpeakerParameters parameters = new SpeakerParameters { LowerDiameter = d1 };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет возврат ошибки валидации при выходе диаметра верхнего динамика D2
        /// за границы допустимого диапазона (40–190 мм).
        /// </summary>
        /// <param name="d2">Тестируемое значение диаметра верхнего динамика D2, мм.</param>
        [DataTestMethod]
        [DataRow(39.9)]
        [DataRow(190.1)]
        public void ValidateUpperDiameter_OutOfRange_ReturnsError(double d2)
        {
            SpeakerParameters parameters = new SpeakerParameters { UpperDiameter = d2 };
            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет нарушение условия собираемости по ширине для нижнего динамика D1,
        /// когда боковой отступ B1 меньше 25 мм или отрицателен.
        /// </summary>
        /// <param name="width">Ширина корпуса W, мм.</param>
        /// <param name="d1">Диаметр нижнего динамика D1, мм.</param>
        [DataTestMethod]
        [DataRow(160.0, 120.0)]
        [DataRow(150.0, 200.0)]
        public void ValidateSideOffsetB1_BelowMinimum_ReturnsError(double width, double d1)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Width = width,
                LowerDiameter = d1
            };

            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет нарушение условия собираемости по ширине для верхнего динамика D2,
        /// когда боковой отступ B2 меньше 55 мм или отрицателен.
        /// </summary>
        /// <param name="width">Ширина корпуса W, мм.</param>
        /// <param name="d2">Диаметр верхнего динамика D2, мм.</param>
        [DataTestMethod]
        [DataRow(160.0, 60.0)]
        [DataRow(150.0, 180.0)]
        public void ValidateSideOffsetB2_BelowMinimum_ReturnsError(double width, double d2)
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Width = width,
                UpperDiameter = d2
            };

            List<string> errors = parameters.ValidateAll();
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет нарушение условия собираемости по высоте,
        /// когда верхний отступ N2 меньше 30 мм или отрицателен.
        /// </summary>
        /// <param name="height">Высота корпуса H, мм.</param>
        /// <param name="d1">Диаметр нижнего динамика D1, мм.</param>
        /// <param name="d2">Диаметр верхнего динамика D2, мм.</param>
        [DataTestMethod]
        [DataRow(220.0, 120.0, 60.0)]
        [DataRow(200.0, 200.0, 180.0)]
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
            Assert.IsTrue(errors.Count > 0);
        }

        /// <summary>
        /// Проверяет выброс исключения <see cref="ArgumentException"/>
        /// при вызове <see cref="SpeakerParameters.CheckDependentParametersValue"/>
        /// с некорректными параметрами.
        /// </summary>
        [TestMethod]
        public void CheckDependentParametersValue_InvalidParameters_ThrowsArgumentException()
        {
            SpeakerParameters parameters = new SpeakerParameters
            {
                Height = 600.0
            };

            Assert.ThrowsException<ArgumentException>(
                () => parameters.CheckDependentParametersValue());
        }
    }
}