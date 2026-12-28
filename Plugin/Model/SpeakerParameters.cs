namespace Model
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Хранит параметры компьютерной аудиоколонки, рассчитывает зависимые
    /// размеры и динамические границы допустимых значений.
    /// </summary>
    public class SpeakerParameters
    {
        /// <summary>
        /// Неизменяемая константа зазора между динамиками g, мм.
        /// </summary>
        public const double Gap = 15.0;

        /// <summary>
        /// Неизменяемая константа отступа нижнего динамика N1, мм.
        /// </summary>
        public const double OffsetN1 = 15.0;

        /// <summary>
        /// Базовый минимум высоты корпуса H, мм.
        /// </summary>
        public const double BaseMinHeight = 200.0;

        /// <summary>
        /// Максимум высоты корпуса H, мм.
        /// </summary>
        public const double MaxHeight = 500.0;

        /// <summary>
        /// Минимум глубины корпуса D, мм.
        /// </summary>
        public const double MinDepth = 120.0;

        /// <summary>
        /// Максимум глубины корпуса D, мм.
        /// </summary>
        public const double MaxDepth = 240.0;

        /// <summary>
        /// Базовый минимум ширины корпуса W, мм.
        /// </summary>
        public const double BaseMinWidth = 150.0;

        /// <summary>
        /// Максимум ширины корпуса W, мм.
        /// </summary>
        public const double MaxWidth = 300.0;

        /// <summary>
        /// Минимум диаметра нижнего динамика D1, мм.
        /// </summary>
        public const double MinLowerDiameter = 100.0;

        /// <summary>
        /// Базовый максимум диаметра нижнего динамика D1, мм.
        /// </summary>
        public const double BaseMaxLowerDiameter = 250.0;

        /// <summary>
        /// Минимум диаметра верхнего динамика D2, мм.
        /// </summary>
        public const double MinUpperDiameter = 40.0;

        /// <summary>
        /// Базовый максимум диаметра верхнего динамика D2, мм.
        /// </summary>
        public const double BaseMaxUpperDiameter = 190.0;

        /// <summary>
        /// Минимум толщины стенки T, мм.
        /// </summary>
        public const double MinWallThickness = 5.0;

        /// <summary>
        /// Максимум толщины стенки T, мм.
        /// </summary>
        public const double MaxWallThickness = 15.0;

        /// <summary>
        /// Минимально допустимый боковой отступ динамика B1, мм.
        /// </summary>
        public const double MinSideOffsetB1 = 25.0;

        /// <summary>
        /// Минимально допустимый боковой отступ динамика B2, мм.
        /// </summary>
        public const double MinSideOffsetB2 = 55.0;

        /// <summary>
        /// Минимально допустимый верхний отступ динамика N2, мм.
        /// </summary>
        public const double MinTopOffsetN2 = 30.0;

        /// <summary>
        /// Минимально допустимый радиус скругления рёбер, мм.
        /// </summary>
        public const double MinFilletRadius = 2.0;

        /// <summary>
        /// Максимально допустимый радиус скругления рёбер, мм.
        /// </summary>
        public const double MaxFilletRadius = 10.0;

        /// <summary>
        /// Минимально допустимая высота опорных ножек, мм.
        /// </summary>
        public const double MinLegHeight = 2.0;

        /// <summary>
        /// Максимально допустимая высота опорных ножек, мм.
        /// </summary>
        public const double MaxLegHeight = 7.0;

        //TODO: XML-comments
        private double _height;
        private double _depth;
        private double _width;
        private double _lowerDiameter;
        private double _upperDiameter;
        private double _wallThickness;

        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// <see cref="SpeakerParameters"/> значениями по умолчанию.
        /// </summary>
        public SpeakerParameters()
        {
            _height = 320.0;
            _depth = 180.0;
            _width = 200.0;
            _lowerDiameter = 130.0;
            _upperDiameter = 70.0;
            _wallThickness = 10.0;
            IsFilletEnabled = false;
            FilletRadius = 5.0;
            IsLegsEnabled = false;
            LegHeight = 4.0;
            UpdateDynamicLimits();
        }

        /// <summary>
        /// Возвращает или задаёт высоту корпуса H, мм.
        /// </summary>
        public double Height
        {
            get
            {
                return _height;
            }

            set
            {
                _height = value;
                UpdateDynamicLimits();
            }
        }

        /// <summary>
        /// Возвращает или задаёт глубину корпуса D, мм.
        /// </summary>
        public double Depth
        {
            get
            {
                return _depth;
            }

            set
            {
                _depth = value;
            }
        }

        /// <summary>
        /// Возвращает или задаёт ширину корпуса W, мм.
        /// </summary>
        public double Width
        {
            get
            {
                return _width;
            }

            set
            {
                _width = value;
                UpdateDynamicLimits();
            }
        }

        /// <summary>
        /// Возвращает или задаёт диаметр нижнего динамика D1, мм.
        /// </summary>
        public double LowerDiameter
        {
            get
            {
                return _lowerDiameter;
            }

            set
            {
                _lowerDiameter = value;
                UpdateDynamicLimits();
            }
        }

        /// <summary>
        /// Возвращает или задаёт диаметр верхнего динамика D2, мм.
        /// </summary>
        public double UpperDiameter
        {
            get
            {
                return _upperDiameter;
            }

            set
            {
                _upperDiameter = value;
                UpdateDynamicLimits();
            }
        }

        /// <summary>
        /// Возвращает или задаёт толщину стенок колонки T, мм.
        /// </summary>
        public double WallThickness
        {
            get
            {
                return _wallThickness;
            }

            set
            {
                _wallThickness = value;
            }
        }

        /// <summary>
        /// Возвращает или задаёт признак включения скругления рёбер.
        /// </summary>
        public bool IsFilletEnabled { get; set; }

        /// <summary>
        /// Возвращает или задаёт радиус скругления внешних рёбер, мм.
        /// </summary>
        public double FilletRadius { get; set; }

        /// <summary>
        /// Возвращает или задаёт признак добавления опорных ножек.
        /// </summary>
        public bool IsLegsEnabled { get; set; }

        /// <summary>
        /// Возвращает или задаёт высоту опорных ножек, мм.
        /// </summary>
        public double LegHeight { get; set; }

        /// <summary>
        /// Динамический нижний предел высоты H, мм.
        /// </summary>
        public double DynamicMinHeight { get; private set; }

        /// <summary>
        /// Динамический нижний предел ширины W, мм.
        /// </summary>
        public double DynamicMinWidth { get; private set; }

        /// <summary>
        /// Динамический верхний предел диаметра D1, мм.
        /// </summary>
        public double DynamicMaxLowerDiameter { get; private set; }

        /// <summary>
        /// Динамический верхний предел диаметра D2, мм.
        /// </summary>
        public double DynamicMaxUpperDiameter { get; private set; }

        /// <summary>
        /// Расчётный боковой отступ нижнего динамика B1, мм.
        /// </summary>
        public double SideOffsetB1
        {
            get
            {
                return (_width - _lowerDiameter) / 2.0;
            }
        }

        /// <summary>
        /// Расчётный боковой отступ верхнего динамика B2, мм.
        /// </summary>
        public double SideOffsetB2
        {
            get
            {
                return (_width - _upperDiameter) / 2.0;
            }
        }

        /// <summary>
        /// Расчётный верхний отступ верхнего динамика N2, мм.
        /// </summary>
        public double TopOffsetN2
        {
            get
            {
                return _height
                    - (Gap + OffsetN1)
                    - _lowerDiameter
                    - _upperDiameter;
            }
        }

        /// <summary>
        /// Динамически пересчитывает минимальные и максимальные границы
        /// зависимых параметров по формулам из ТЗ.
        /// </summary>
        public void UpdateDynamicLimits()
        {
            double fixedVertical = Gap + OffsetN1;

            DynamicMinHeight = Math.Max(
                BaseMinHeight,
                _lowerDiameter + _upperDiameter + 
                fixedVertical + MinTopOffsetN2);

            double minWidthForD1 = _lowerDiameter + (MinSideOffsetB1 * 2.0);
            double minWidthForD2 = _upperDiameter + (MinSideOffsetB2 * 2.0);
            DynamicMinWidth = Math.Max(
                BaseMinWidth,
                Math.Max(minWidthForD1, minWidthForD2));

            double maxD1ByWidth = _width - (MinSideOffsetB1 * 2.0);
            double maxD1ByHeight =
                _height - _upperDiameter - MinTopOffsetN2 - fixedVertical;
            DynamicMaxLowerDiameter = Math.Min(
                BaseMaxLowerDiameter,
                Math.Min(maxD1ByWidth, maxD1ByHeight));

            double maxD2ByWidth = _width - (MinSideOffsetB2 * 2.0);
            double maxD2ByHeight =
                _height - _lowerDiameter - MinTopOffsetN2 - fixedVertical;
            DynamicMaxUpperDiameter = Math.Min(
                BaseMaxUpperDiameter,
                Math.Min(maxD2ByWidth, maxD2ByHeight));
        }

        /// <summary>
        /// Проверяет выполнение всех диапазонов и геометрических
        /// ограничений. При наличии нарушений выбрасывает
        /// <see cref="ArgumentException"/>.
        /// </summary>
        public void CheckDependentParametersValue()
        {
            List<string> errors = ValidateAll();
            if (errors.Count > 0)
            {
                throw new ArgumentException(
                    string.Join(Environment.NewLine, errors));
            }
        }

        /// <summary>
        /// Возвращает список всех текущих ошибок валидации параметров.
        /// </summary>
        /// <returns>
        /// Список сообщений об ошибках (пустой при корректных данных).
        /// </returns>
        public List<string> ValidateAll()
        {
            UpdateDynamicLimits();
            List<string> errors = new List<string>();

            if (_height < BaseMinHeight || _height > MaxHeight)
            {
                errors.Add(
                    "Высота (H): значение должно быть в диапазоне "
                    + $"от {BaseMinHeight} до {MaxHeight} мм");
            }

            if (_width < BaseMinWidth || _width > MaxWidth)
            {
                errors.Add(
                    "Ширина (W): значение должно быть в диапазоне "
                    + $"от {BaseMinWidth} до {MaxWidth} мм");
            }

            if (_depth < MinDepth || _depth > MaxDepth)
            {
                errors.Add(
                    "Глубина (D): значение должно быть в диапазоне "
                    + $"от {MinDepth} до {MaxDepth} мм");
            }

            if (_wallThickness < MinWallThickness
                || _wallThickness > MaxWallThickness)
            {
                errors.Add(
                    "Толщина стенок (T): значение должно быть в диапазоне "
                    + $"от {MinWallThickness} до {MaxWallThickness} мм");
            }

            if (_lowerDiameter < MinLowerDiameter
                || _lowerDiameter > BaseMaxLowerDiameter)
            {
                errors.Add(
                    "Динамик 1 (D1): значение должно быть в диапазоне "
                    + $"от {MinLowerDiameter} до {BaseMaxLowerDiameter} мм");
            }

            if (_upperDiameter < MinUpperDiameter
                || _upperDiameter > BaseMaxUpperDiameter)
            {
                errors.Add(
                    "Динамик 2 (D2): значение должно быть в диапазоне "
                    + $"от {MinUpperDiameter} до {BaseMaxUpperDiameter} мм");
            }

            if (SideOffsetB1 < 0)
            {
                errors.Add(
                    "Боковые отступы нижнего динамика (B1): "
                    + "значение не может быть отрицательным");
            }
            else if (SideOffsetB1 < MinSideOffsetB1)
            {
                errors.Add(
                    "Нарушено условие собираемости по ширине для D1: "
                    + $"отступ B1 должен быть не менее {MinSideOffsetB1} мм");
            }

            if (SideOffsetB2 < 0)
            {
                errors.Add(
                    "Боковые отступы верхнего динамика (B2): "
                    + "значение не может быть отрицательным");
            }
            else if (SideOffsetB2 < MinSideOffsetB2)
            {
                errors.Add(
                    "Нарушено условие собираемости по ширине для D2: "
                    + $"отступ B2 должен быть не менее {MinSideOffsetB2} мм");
            }

            if (TopOffsetN2 < 0)
            {
                errors.Add(
                    "Отступ верхнего динамика от верхнего края (N2): "
                    + "значение не может быть отрицательным");
            }
            else if (TopOffsetN2 < MinTopOffsetN2)
            {
                errors.Add(
                    "Нарушено условие собираемости по высоте: "
                    + $"отступ N2 должен быть не менее {MinTopOffsetN2} мм");
            }

            if (IsFilletEnabled
                && (FilletRadius < MinFilletRadius
                    || FilletRadius > MaxFilletRadius))
            {
                errors.Add(
                    "Радиус скругления: значение должно быть в диапазоне "
                    + $"от {MinFilletRadius} до {MaxFilletRadius} мм");
            }

            if (IsLegsEnabled
                && (LegHeight < MinLegHeight || LegHeight > MaxLegHeight))
            {
                errors.Add(
                    "Высота ножек: значение должно быть в диапазоне "
                    + $"от {MinLegHeight} до {MaxLegHeight} мм");
            }

            return errors;
        }
    }
}