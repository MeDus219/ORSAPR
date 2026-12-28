namespace ORSAPR
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Model;
    using Wrapper;

    //TODO: переименовать форму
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
            _initialBounds = new Dictionary<Control, Rectangle>();
            _initialFontSizes = new Dictionary<Control, float>();
            ClearAllTextBoxes();
            ResetFieldColors();
            SubscribeFieldEvents();
        }

        /// <summary>
        /// Проверяет корректность введённых параметров, запускает
        /// КОМПАС-3D и выполняет построение 3D-модели аудиоколонки.
        /// </summary>
        public void BuildModel()
        {
            if (!ValidateAndRefresh(true))
            {
                MessageBox.Show(
                    "Фигура не может быть построена. "
                    + "Проверьте выделенные поля.",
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
        /// Выполняет инициализацию параметров пропорционального
        /// масштабирования интерфейса после полной загрузки окна формы.
        /// </summary>
        /// <param name="e">Аргументы события загрузки формы.</param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitializeScaling();
        }

        private void SubscribeFieldEvents()
        {
            textBoxH.TextChanged += ParameterField_TextChanged;
            textBoxW.TextChanged += ParameterField_TextChanged;
            textBoxD.TextChanged += ParameterField_TextChanged;
            textBoxT.TextChanged += ParameterField_TextChanged;
            textBoxD1.TextChanged += ParameterField_TextChanged;
            textBoxD2.TextChanged += ParameterField_TextChanged;

            checkBoxFillet.CheckedChanged += CheckBoxFillet_CheckedChanged;
            checkBoxLegs.CheckedChanged += CheckBoxLegs_CheckedChanged;
            textBoxFilletRadius.Leave += ParameterField_Changed;
            textBoxLegHeight.Leave += ParameterField_Changed;
            textBoxFilletRadius.KeyPress += TextBox_OnlyDigitKeyPress;
            textBoxLegHeight.KeyPress += TextBox_OnlyDigitKeyPress;
        }

        //TODO: duplication
        private void CheckBoxFillet_CheckedChanged(object sender, EventArgs e)
        {
            textBoxFilletRadius.Enabled = checkBoxFillet.Checked;
            if (!checkBoxFillet.Checked)
            {
                textBoxFilletRadius.Clear();
                textBoxFilletRadius.BackColor = SystemColors.Control;
            }
            else
            {
                textBoxFilletRadius.BackColor = ValidBackColor;
            }

            ValidateAndRefresh(false);
        }

        //TODO: duplication
        private void CheckBoxLegs_CheckedChanged(object sender, EventArgs e)
        {
            textBoxLegHeight.Enabled = checkBoxLegs.Checked;
            if (!checkBoxLegs.Checked)
            {
                textBoxLegHeight.Clear();
                textBoxLegHeight.BackColor = SystemColors.Control;
            }
            else
            {
                textBoxLegHeight.BackColor = ValidBackColor;
            }

            ValidateAndRefresh(false);
        }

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

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized
                || _initialClientSize.Width <= 0
                || _initialClientSize.Height <= 0)
            {
                return;
            }

            float scaleX = (float)ClientSize.Width / _initialClientSize.Width;
            float scaleY =
                (float)ClientSize.Height / _initialClientSize.Height;
            float fontScale = Math.Min(scaleX, scaleY);

            SuspendLayout();
            ApplyControlScaling(this, scaleX, scaleY, fontScale);
            ResumeLayout(true);
        }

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
                if (_initialFontSizes.TryGetValue(
                    control,
                    out initialFontSize))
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
            checkBoxFillet.Checked = false;
            textBoxFilletRadius.Clear();
            textBoxFilletRadius.Enabled = false;
            checkBoxLegs.Checked = false;
            textBoxLegHeight.Clear();
            textBoxLegHeight.Enabled = false;
            richTextBoxNotifications.Clear();
        }

        private bool TryParseDouble(string text, out double value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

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

            double filletRadius = 5.0;
            bool validFillet = !checkBoxFillet.Checked
                || ValidateSingleField(
                    textBoxFilletRadius,
                    "Радиус скругления",
                    SpeakerParameters.MinFilletRadius,
                    SpeakerParameters.MaxFilletRadius,
                    validateEmptyFields,
                    errors,
                    out filletRadius);

            double legHeight = 4.0;
            bool validLegs = !checkBoxLegs.Checked
                || ValidateSingleField(
                    textBoxLegHeight,
                    "Высота ножек",
                    SpeakerParameters.MinLegHeight,
                    SpeakerParameters.MaxLegHeight,
                    validateEmptyFields,
                    errors,
                    out legHeight);

            _parameters.IsFilletEnabled = checkBoxFillet.Checked;
            if (checkBoxFillet.Checked && validFillet)
            {
                _parameters.FilletRadius = filletRadius;
            }

            _parameters.IsLegsEnabled = checkBoxLegs.Checked;
            if (checkBoxLegs.Checked && validLegs)
            {
                _parameters.LegHeight = legHeight;
            }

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
            richTextBoxNotifications.Text = string.Join(
                Environment.NewLine,
                errors);
            return validH
                && validW
                && validD
                && validT
                && validD1
                && validD2
                && validFillet
                && validLegs
                && errors.Count == 0;
        }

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
                    $"{title}: значение должно быть в диапазоне "
                    + $"от {min} до {max} мм");
                return false;
            }

            return true;
        }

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
            textBoxFilletRadius.BackColor = checkBoxFillet.Checked
                ? ValidBackColor
                : SystemColors.Control;
            textBoxLegHeight.BackColor = checkBoxLegs.Checked
                ? ValidBackColor
                : SystemColors.Control;
        }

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

        private void TextBox_OnlyDigitKeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            bool isControl = char.IsControl(e.KeyChar);
            bool isDigit = char.IsDigit(e.KeyChar);
            bool isSeparator = e.KeyChar == ',' || e.KeyChar == '.';
            if (!isControl && !isDigit && !isSeparator)
            {
                e.Handled = true;
            }
        }

        private void ParameterField_TextChanged(object sender, EventArgs e)
        {
            UpdateCalculatedFieldsOnly();
        }

        private void ParameterField_Changed(object sender, EventArgs e)
        {
            ValidateAndRefresh(false);
        }

        private void ButtonBuild_Click(object sender, EventArgs e)
        {
            BuildModel();
        }
    }
}