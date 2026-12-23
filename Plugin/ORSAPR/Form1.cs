namespace ORSAPR
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Model;
    using Wrapper;

    /// <summary>
    /// Главное окно пользовательского интерфейса плагина построения
    /// 3D-модели компьютерной аудиоколонки в системе КОМПАС-3D.
    /// </summary>
    public partial class Form1 : Form
    {
        //TODO: XML-comments
        private static readonly Color ErrorBackColor = Color.LightCoral;
        private static readonly Color ValidBackColor = SystemColors.Window;

        private readonly AudioSpeakerBuilder _builder;
        private readonly SpeakerParameters _parameters;
        private readonly Dictionary<Control, Rectangle> _initialBounds;
        private readonly Dictionary<Control, float> _initialFontSizes;

        private Size _initialClientSize;


        /// <summary>
        /// Инициализирует главный интерфейс, очищает поля ввода
        /// и настраивает обработчики изменений параметров.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            groupBoxNotifications.Text = "Уведомления";
            richTextBoxNotifications.ForeColor = Color.Red;
            _builder = new AudioSpeakerBuilder();
            _parameters = new SpeakerParameters();
            ClearAllTextBoxes();
            ResetFieldColors();
            textBoxH.TextChanged += ParameterField_TextChanged;
            textBoxW.TextChanged += ParameterField_TextChanged;
            textBoxD.TextChanged += ParameterField_TextChanged;
            textBoxT.TextChanged += ParameterField_TextChanged;
            textBoxD1.TextChanged += ParameterField_TextChanged;
            textBoxD2.TextChanged += ParameterField_TextChanged;
            _initialBounds = new Dictionary<Control, Rectangle>();
            _initialFontSizes = new Dictionary<Control, float>();
        }

        /// <summary>
        /// Проверяет корректность всех введённых параметров, запускает КОМПАС-3D
        /// и выполняет построение 3D-модели аудиоколонки.
        /// </summary>
        public void BuildModel()
        {
            if (!ValidateAndRefresh(true))
            {
                MessageBox.Show(
                    "Фигура не может быть построена. Проверьте выделенные поля.",
                    "Ошибка построения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            buttonBuild.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                _builder.Build(_parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка построения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                buttonBuild.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Выполняет инициализацию параметров пропорционального масштабирования
        /// элементов интерфейса после полной загрузки окна формы.
        /// </summary>
        /// <param name="e">Аргументы события загрузки формы.</param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeScaling();
        }

        /// <summary>
        /// Запоминает исходные размеры окна и дочерних элементов управления
        /// для корректного масштабирования при развёртывании на весь экран.
        /// </summary>
        private void InitializeScaling()
        {
            AutoScaleMode = AutoScaleMode.None;
            MaximizeBox = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = Size;

            _initialBounds.Clear();
            _initialFontSizes.Clear();
            _initialClientSize = ClientSize;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            groupBoxNotifications.Text = "Уведомления";

            SaveInitialControlMetrics(this);
            Resize -= Form1_Resize;
            Resize += Form1_Resize;
        }

        /// <summary>
        /// Рекурсивно сохраняет начальные координаты, размеры и кегль шрифта
        /// для всех вложенных элементов управления формы.
        /// </summary>
        /// <param name="parent">Родительский контейнер элементов управления.</param>
        private void SaveInitialControlMetrics(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                _initialBounds[control] = control.Bounds;
                _initialFontSizes[control] = control.Font.Size;

                if (control.HasChildren)
                {
                    SaveInitialControlMetrics(control);
                }
            }
        }

        /// <summary>
        /// Пересчитывает размеры и шрифты всех элементов управления при изменении
        /// размеров окна или переходе в полноэкранный режим.
        /// </summary>
        /// <param name="sender">Источник события изменения размера.</param>
        /// <param name="e">Аргументы события.</param>
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized
                || _initialClientSize.Width <= 0
                || _initialClientSize.Height <= 0)
            {
                return;
            }

            float scaleX = (float)ClientSize.Width / _initialClientSize.Width;
            float scaleY = (float)ClientSize.Height / _initialClientSize.Height;
            float fontScale = Math.Min(scaleX, scaleY);

            SuspendLayout();
            ApplyControlScaling(this, scaleX, scaleY, fontScale);
            ResumeLayout(true);
        }

        /// <summary>
        /// Рекурсивно применяет коэффициенты масштабирования координат и шрифтов
        /// ко всем дочерним элементам управления.
        /// </summary>
        /// //TODO: RSDN
        /// <param name="parent">Родительский контейнер элементов управления.</param>
        /// <param name="scaleX">Коэффициент масштабирования по горизонтали.</param>
        /// <param name="scaleY">Коэффициент масштабирования по вертикали.</param>
        /// <param name="fontScale">Коэффициент масштабирования размера шрифта.</param>
        private void ApplyControlScaling(
            Control parent,
            float scaleX,
            float scaleY,
            float fontScale)
        {
            foreach (Control control in parent.Controls)
            {
                Rectangle initialRect;
                if (_initialBounds.TryGetValue(control, out initialRect))
                {
                    control.SetBounds(
                        (int)Math.Round(initialRect.X * scaleX),
                        (int)Math.Round(initialRect.Y * scaleY),
                        (int)Math.Round(initialRect.Width * scaleX),
                        (int)Math.Round(initialRect.Height * scaleY));
                }

                float initialFontSize;
                if (_initialFontSizes.TryGetValue(control, out initialFontSize))
                {
                    float newSize = Math.Max(7.0f, initialFontSize * fontScale);
                    if (Math.Abs(control.Font.Size - newSize) > 0.1f)
                    {
                        control.Font = new Font(
                            control.Font.FontFamily,
                            newSize,
                            control.Font.Style);
                    }
                }

                if (control.HasChildren)
                {
                    ApplyControlScaling(control, scaleX, scaleY, fontScale);
                }
            }
        }

        /// <summary>
        /// Очищает все поля ввода, расчётные поля и окно уведомлений при запуске.
        /// </summary>
        private void ClearAllTextBoxes()
        {
            textBoxH.Clear();
            textBoxW.Clear();
            textBoxD.Clear();
            textBoxT.Clear();
            textBoxD1.Clear();
            textBoxD2.Clear();
            textBoxB1.Clear();
            textBoxB2.Clear();
            textBoxN2.Clear();
            richTextBoxNotifications.Clear();
        }

        /// <summary>
        /// Преобразует строковое значение из текстового поля в вещественное число
        /// с поддержкой разделителей «точка» и «запятая».
        /// </summary>
        /// <param name="text">Введённая пользователем строка.</param>
        /// <param name="value">Результат преобразования в число типа <see cref="double"/>.</param>
        /// <returns><c>true</c>, если строка успешно распознана как число; иначе <c>false</c>.</returns>
        private bool TryParseDouble(string text, out double value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        /// <summary>
        /// Выполняет валидацию всех вводимых и расчётных параметров, обновляет
        /// цветовую индикацию полей и выводит список ошибок в блок уведомлений.
        /// </summary>
        /// <param name="validateEmptyFields">Признак необходимости считать пустые поля ошибкой.</param>
        /// <returns><c>true</c>, если все параметры корректны; иначе <c>false</c>.</returns>
        private bool ValidateAndRefresh(bool validateEmptyFields)
        {
            List<string> errors = new List<string>();
            ResetFieldColors();
            textBoxB1.Clear();
            textBoxB2.Clear();
            textBoxN2.Clear();

            double h;
            double w;
            double d;
            double t;
            double d1;
            double d2;

            bool validH = ValidateSingleField(
                textBoxH,
                "Высота (H)",
                SpeakerParameters.BaseMinHeight,
                SpeakerParameters.MaxHeight,
                validateEmptyFields,
                errors,
                out h);
            bool validW = ValidateSingleField(
                textBoxW,
                "Ширина (W)",
                SpeakerParameters.BaseMinWidth,
                SpeakerParameters.MaxWidth,
                validateEmptyFields,
                errors,
                out w);
            bool validD = ValidateSingleField(
                textBoxD,
                "Глубина (D)",
                SpeakerParameters.MinDepth,
                SpeakerParameters.MaxDepth,
                validateEmptyFields,
                errors,
                out d);
            bool validT = ValidateSingleField(
                textBoxT,
                "Толщина стенок (T)",
                SpeakerParameters.MinWallThickness,
                SpeakerParameters.MaxWallThickness,
                validateEmptyFields,
                errors,
                out t);
            bool validD1 = ValidateSingleField(
                textBoxD1,
                "Динамик 1 (D1)",
                SpeakerParameters.MinLowerDiameter,
                SpeakerParameters.BaseMaxLowerDiameter,
                validateEmptyFields,
                errors,
                out d1);
            bool validD2 = ValidateSingleField(
                textBoxD2,
                "Динамик 2 (D2)",
                SpeakerParameters.MinUpperDiameter,
                SpeakerParameters.BaseMaxUpperDiameter,
                validateEmptyFields,
                errors,
                out d2);

            if (validH && validW && validD && validT && validD1 && validD2)
            {
                _parameters.Height = h;
                _parameters.Width = w;
                _parameters.Depth = d;
                _parameters.WallThickness = t;
                _parameters.LowerDiameter = d1;
                _parameters.UpperDiameter = d2;

                textBoxB1.Text = _parameters.SideOffsetB1.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);
                textBoxB2.Text = _parameters.SideOffsetB2.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);
                textBoxN2.Text = _parameters.TopOffsetN2.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);

                SetColors();
                errors.AddRange(_parameters.ValidateAll());
            }

            richTextBoxNotifications.ForeColor = Color.Red;
            richTextBoxNotifications.Text = string.Join(Environment.NewLine, errors);
            return validH
                && validW
                && validD
                && validT
                && validD1
                && validD2
                && errors.Count == 0;
        }

        /// <summary>
        /// Проверяет отдельное текстовое поле на пустоту, числовой формат
        /// и попадание в заданный диапазон допустимых значений.
        /// </summary>
        /// <param name="box">Проверяемое текстовое поле.</param>
        /// <param name="title">Отображаемое название параметра для текста ошибки.</param>
        /// <param name="min">Минимально допустимое значение параметра, мм.</param>
        /// <param name="max">Максимально допустимое значение параметра, мм.</param>
        /// <param name="validateEmpty">Признак проверки поля на пустое значение.</param>
        /// <param name="errors">Список для накопления сообщений об ошибках.</param>
        /// <param name="value">Распознанное числовое значение параметра.</param>
        /// <returns><c>true</c>, если значение корректно; иначе <c>false</c>.</returns>
        private bool ValidateSingleField(
            TextBox box,
            string title,
            double min,
            double max,
            bool validateEmpty,
            List<string> errors,
            out double value)
        {
            if (string.IsNullOrWhiteSpace(box.Text))
            {
                value = 0.0;
                if (validateEmpty)
                {
                    box.BackColor = ErrorBackColor;
                    errors.Add(title + ": нужны числовые значения");
                }

                return false;
            }

            if (!TryParseDouble(box.Text, out value))
            {
                box.BackColor = ErrorBackColor;
                errors.Add(title + ": нужны числовые значения");
                return false;
            }

            if (value < min || value > max)
            {
                box.BackColor = ErrorBackColor;
                errors.Add(
                    string.Format(
                        "{0}: значение должно быть в диапазоне от {1} до {2} мм",
                        title,
                        min,
                        max));
                return false;
            }

            return true;
        }

        /// <summary>
        /// Выполняет перерасчёт зависимых отступов B1, B2 и N2 в реальном времени,
        /// когда во всех шести полях ввода указаны корректные числовые значения.
        /// </summary>
        private void UpdateCalculatedFieldsOnly()
        {
            double h;
            double w;
            double d;
            double t;
            double d1;
            double d2;

            if (TryParseDouble(textBoxH.Text, out h)
                && TryParseDouble(textBoxW.Text, out w)
                && TryParseDouble(textBoxD.Text, out d)
                && TryParseDouble(textBoxT.Text, out t)
                && TryParseDouble(textBoxD1.Text, out d1)
                && TryParseDouble(textBoxD2.Text, out d2))
            {
                _parameters.Height = h;
                _parameters.Width = w;
                _parameters.Depth = d;
                _parameters.WallThickness = t;
                _parameters.LowerDiameter = d1;
                _parameters.UpperDiameter = d2;

                textBoxB1.Text = _parameters.SideOffsetB1.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);
                textBoxB2.Text = _parameters.SideOffsetB2.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);
                textBoxN2.Text = _parameters.TopOffsetN2.ToString(
                    "0.##",
                    CultureInfo.CurrentCulture);
            }
            else
            {
                textBoxB1.Clear();
                textBoxB2.Clear();
                textBoxN2.Clear();
            }
        }

        /// <summary>
        /// Сбрасывает цвет фона всех полей ввода и расчётных полей к стандартному состоянию.
        /// </summary>
        private void ResetFieldColors()
        {
            textBoxH.BackColor = ValidBackColor;
            textBoxW.BackColor = ValidBackColor;
            textBoxD.BackColor = ValidBackColor;
            textBoxT.BackColor = ValidBackColor;
            textBoxD1.BackColor = ValidBackColor;
            textBoxD2.BackColor = ValidBackColor;
            textBoxB1.BackColor = SystemColors.Control;
            textBoxB2.BackColor = SystemColors.Control;
            textBoxN2.BackColor = SystemColors.Control;
        }

        /// <summary>
        /// Выделяет красным фоном поля расчётных параметров B1, B2 и N2
        /// при нарушении минимально допустимых отступов собираемости.
        /// </summary>
        private void SetColors()
        {
            if (_parameters.SideOffsetB1 < SpeakerParameters.MinSideOffsetB1)
            {
                textBoxB1.BackColor = ErrorBackColor;
            }

            if (_parameters.SideOffsetB2 < SpeakerParameters.MinSideOffsetB2)
            {
                textBoxB2.BackColor = ErrorBackColor;
            }

            if (_parameters.TopOffsetN2 < SpeakerParameters.MinTopOffsetN2)
            {
                textBoxN2.BackColor = ErrorBackColor;
            }
        }

        /// <summary>
        /// Блокирует ввод недопустимых символов в числовые поля, разрешая только цифры,
        /// управляющие клавиши и десятичные разделители.
        /// </summary>
        /// <param name="sender">Источник события нажатия клавиши.</param>
        /// <param name="e">Аргументы события нажатия клавиши.</param>
        private void TextBox_OnlyDigitKeyPress(object sender, KeyPressEventArgs e)
        {
            bool isControl = char.IsControl(e.KeyChar);
            bool isDigit = char.IsDigit(e.KeyChar);
            bool isSeparator = e.KeyChar == ',' || e.KeyChar == '.';
            if (!isControl && !isDigit && !isSeparator)
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Обрабатывает изменение текста в полях ввода для мгновенного обновления
        /// расчётных параметров B1, B2 и N2.
        /// </summary>
        /// <param name="sender">Источник события изменения текста.</param>
        /// <param name="e">Аргументы события.</param>
        private void ParameterField_TextChanged(object sender, EventArgs e)
        {
            UpdateCalculatedFieldsOnly();
        }

        /// <summary>
        /// Запускает валидацию и подсветку ошибок после завершения ввода и потери фокуса полем.
        /// </summary>
        /// <param name="sender">Источник события потери фокуса.</param>
        /// <param name="e">Аргументы события.</param>
        private void ParameterField_Changed(object sender, EventArgs e)
        {
            ValidateAndRefresh(false);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки «Построить модель».
        /// </summary>
        /// <param name="sender">Источник события нажатия кнопки.</param>
        /// <param name="e">Аргументы события.</param>
        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            BuildModel();
        }

        private void Label3Click(object sender, EventArgs e)
        {

        }

        private void Label7Click(object sender, EventArgs e)
        {

        }

        private void PictureBox1Click_1(object sender, EventArgs e)
        {

        }

        private void GroupBox2Enter(object sender, EventArgs e)
        {

        }

        private void Label5Click(object sender, EventArgs e)
        {

        }

        private void Label4Click(object sender, EventArgs e)
        {

        }

        private void TextBox7TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox8TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1Load(object sender, EventArgs e)
        {

        }
    }
}
