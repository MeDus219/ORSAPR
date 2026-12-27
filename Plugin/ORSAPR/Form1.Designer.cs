namespace ORSAPR
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">
        /// истинно, если управляемый ресурс должен быть удален;
        /// иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxH = new System.Windows.Forms.TextBox();
            this.textBoxW = new System.Windows.Forms.TextBox();
            this.textBoxD2 = new System.Windows.Forms.TextBox();
            this.textBoxD1 = new System.Windows.Forms.TextBox();
            this.textBoxT = new System.Windows.Forms.TextBox();
            this.textBoxD = new System.Windows.Forms.TextBox();
            this.lblLimitH = new System.Windows.Forms.Label();
            this.lblLimitW = new System.Windows.Forms.Label();
            this.lblLimitD = new System.Windows.Forms.Label();
            this.lblLimitT = new System.Windows.Forms.Label();
            this.lblLimitD1 = new System.Windows.Forms.Label();
            this.lblLimitD2 = new System.Windows.Forms.Label();
            this.lblB1 = new System.Windows.Forms.Label();
            this.lblB2 = new System.Windows.Forms.Label();
            this.lblN2 = new System.Windows.Forms.Label();
            this.buttonBuild = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxB1 = new System.Windows.Forms.TextBox();
            this.textBoxB2 = new System.Windows.Forms.TextBox();
            this.textBoxN2 = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBoxNotifications = new System.Windows.Forms.GroupBox();
            this.richTextBoxNotifications = new System.Windows.Forms.RichTextBox();
            this.checkBoxFillet = new System.Windows.Forms.CheckBox();
            this.checkBoxLegs = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxLegHeight = new System.Windows.Forms.TextBox();
            this.textBoxFilletRadius = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBoxNotifications.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBoxH
            // 
            this.textBoxH.BackColor = System.Drawing.Color.White;
            this.textBoxH.Location = new System.Drawing.Point(168, 31);
            this.textBoxH.Name = "textBoxH";
            this.textBoxH.Size = new System.Drawing.Size(117, 26);
            this.textBoxH.TabIndex = 0;
            this.textBoxH.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxH.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxW
            // 
            this.textBoxW.Location = new System.Drawing.Point(168, 75);
            this.textBoxW.Name = "textBoxW";
            this.textBoxW.Size = new System.Drawing.Size(117, 26);
            this.textBoxW.TabIndex = 1;
            this.textBoxW.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxW.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxD2
            // 
            this.textBoxD2.Location = new System.Drawing.Point(168, 249);
            this.textBoxD2.Name = "textBoxD2";
            this.textBoxD2.Size = new System.Drawing.Size(117, 26);
            this.textBoxD2.TabIndex = 2;
            this.textBoxD2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxD2.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxD1
            // 
            this.textBoxD1.BackColor = System.Drawing.Color.White;
            this.textBoxD1.Location = new System.Drawing.Point(168, 204);
            this.textBoxD1.Name = "textBoxD1";
            this.textBoxD1.Size = new System.Drawing.Size(117, 26);
            this.textBoxD1.TabIndex = 3;
            this.textBoxD1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxD1.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxT
            // 
            this.textBoxT.Location = new System.Drawing.Point(168, 163);
            this.textBoxT.Name = "textBoxT";
            this.textBoxT.Size = new System.Drawing.Size(117, 26);
            this.textBoxT.TabIndex = 4;
            this.textBoxT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxT.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxD
            // 
            this.textBoxD.Location = new System.Drawing.Point(168, 120);
            this.textBoxD.Name = "textBoxD";
            this.textBoxD.Size = new System.Drawing.Size(117, 26);
            this.textBoxD.TabIndex = 5;
            this.textBoxD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxD.Leave += new System.EventHandler(this.ParameterField_Changed);
            // 
            // lblLimitH
            // 
            this.lblLimitH.AutoSize = true;
            this.lblLimitH.Location = new System.Drawing.Point(6, 37);
            this.lblLimitH.Name = "lblLimitH";
            this.lblLimitH.Size = new System.Drawing.Size(92, 20);
            this.lblLimitH.TabIndex = 6;
            this.lblLimitH.Text = "Высота (H)";
            // 
            // lblLimitW
            // 
            this.lblLimitW.AutoSize = true;
            this.lblLimitW.Location = new System.Drawing.Point(6, 81);
            this.lblLimitW.Name = "lblLimitW";
            this.lblLimitW.Size = new System.Drawing.Size(96, 20);
            this.lblLimitW.TabIndex = 7;
            this.lblLimitW.Text = "Ширина (W)";
            // 
            // lblLimitD
            // 
            this.lblLimitD.AutoSize = true;
            this.lblLimitD.Location = new System.Drawing.Point(6, 123);
            this.lblLimitD.Name = "lblLimitD";
            this.lblLimitD.Size = new System.Drawing.Size(97, 20);
            this.lblLimitD.TabIndex = 8;
            this.lblLimitD.Text = "Глубина (D)";
            // 
            // lblLimitT
            // 
            this.lblLimitT.AutoSize = true;
            this.lblLimitT.Location = new System.Drawing.Point(6, 169);
            this.lblLimitT.Name = "lblLimitT";
            this.lblLimitT.Size = new System.Drawing.Size(156, 20);
            this.lblLimitT.TabIndex = 9;
            this.lblLimitT.Text = "Толщина стенок (T)";
            // 
            // lblLimitD1
            // 
            this.lblLimitD1.AutoSize = true;
            this.lblLimitD1.Location = new System.Drawing.Point(6, 210);
            this.lblLimitD1.Name = "lblLimitD1";
            this.lblLimitD1.Size = new System.Drawing.Size(124, 20);
            this.lblLimitD1.TabIndex = 10;
            this.lblLimitD1.Text = "Динамик 1 (D1)";
            // 
            // lblLimitD2
            // 
            this.lblLimitD2.AutoSize = true;
            this.lblLimitD2.Location = new System.Drawing.Point(6, 255);
            this.lblLimitD2.Name = "lblLimitD2";
            this.lblLimitD2.Size = new System.Drawing.Size(124, 20);
            this.lblLimitD2.TabIndex = 11;
            this.lblLimitD2.Text = "Динамик 2 (D2)";
            // 
            // lblB1
            // 
            this.lblB1.AutoSize = true;
            this.lblB1.Location = new System.Drawing.Point(6, 37);
            this.lblB1.Name = "lblB1";
            this.lblB1.Size = new System.Drawing.Size(325, 20);
            this.lblB1.TabIndex = 12;
            this.lblB1.Text = "Боковые отступы нижнего динамика (B1):";
            // 
            // lblB2
            // 
            this.lblB2.AutoSize = true;
            this.lblB2.Location = new System.Drawing.Point(6, 81);
            this.lblB2.Name = "lblB2";
            this.lblB2.Size = new System.Drawing.Size(330, 20);
            this.lblB2.TabIndex = 13;
            this.lblB2.Text = "Боковые отступы верхнего динамика (B2):";
            // 
            // lblN2
            // 
            this.lblN2.AutoSize = true;
            this.lblN2.Location = new System.Drawing.Point(6, 124);
            this.lblN2.Name = "lblN2";
            this.lblN2.Size = new System.Drawing.Size(385, 20);
            this.lblN2.TabIndex = 14;
            this.lblN2.Text = "Отступ верхнего динамика от верхнего края (N2):";
            // 
            // buttonBuild
            // 
            this.buttonBuild.Location = new System.Drawing.Point(180, 586);
            this.buttonBuild.Name = "buttonBuild";
            this.buttonBuild.Size = new System.Drawing.Size(186, 37);
            this.buttonBuild.TabIndex = 16;
            this.buttonBuild.Text = "Построить модель";
            this.buttonBuild.UseVisualStyleBackColor = true;
            this.buttonBuild.Click += new System.EventHandler(this.ButtonBuild_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Location = new System.Drawing.Point(541, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(775, 534);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Информация об объекте";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.ErrorImage = global::ORSAPR.Properties.Resources._FB62809F_D808_4CE5_B991_263D0FB0DD8C_;
            this.pictureBox1.Image = global::ORSAPR.Properties.Resources._FB62809F_D808_4CE5_B991_263D0FB0DD8C_;
            this.pictureBox1.InitialImage = global::ORSAPR.Properties.Resources._FB62809F_D808_4CE5_B991_263D0FB0DD8C_;
            this.pictureBox1.Location = new System.Drawing.Point(6, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(763, 503);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.textBoxH);
            this.groupBox2.Controls.Add(this.textBoxW);
            this.groupBox2.Controls.Add(this.textBoxD2);
            this.groupBox2.Controls.Add(this.textBoxD1);
            this.groupBox2.Controls.Add(this.textBoxT);
            this.groupBox2.Controls.Add(this.textBoxD);
            this.groupBox2.Controls.Add(this.lblLimitD2);
            this.groupBox2.Controls.Add(this.lblLimitH);
            this.groupBox2.Controls.Add(this.lblLimitD1);
            this.groupBox2.Controls.Add(this.lblLimitW);
            this.groupBox2.Controls.Add(this.lblLimitT);
            this.groupBox2.Controls.Add(this.lblLimitD);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(413, 297);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Вводимые параметры";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(301, 252);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "40 - 190мм";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(301, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "100 - 250мм";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(301, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "5 - 15мм";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(301, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "120 - 240мм";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(301, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 20);
            this.label2.TabIndex = 13;
            this.label2.Text = "150 - 300мм";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(301, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "200 - 500мм";
            // 
            // textBoxB1
            // 
            this.textBoxB1.BackColor = System.Drawing.Color.White;
            this.textBoxB1.Location = new System.Drawing.Point(397, 37);
            this.textBoxB1.Name = "textBoxB1";
            this.textBoxB1.Size = new System.Drawing.Size(120, 26);
            this.textBoxB1.TabIndex = 24;
            // 
            // textBoxB2
            // 
            this.textBoxB2.Location = new System.Drawing.Point(397, 75);
            this.textBoxB2.Name = "textBoxB2";
            this.textBoxB2.Size = new System.Drawing.Size(120, 26);
            this.textBoxB2.TabIndex = 25;
            // 
            // textBoxN2
            // 
            this.textBoxN2.Location = new System.Drawing.Point(397, 118);
            this.textBoxN2.Name = "textBoxN2";
            this.textBoxN2.Size = new System.Drawing.Size(120, 26);
            this.textBoxN2.TabIndex = 26;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblB1);
            this.groupBox3.Controls.Add(this.textBoxN2);
            this.groupBox3.Controls.Add(this.lblB2);
            this.groupBox3.Controls.Add(this.textBoxB2);
            this.groupBox3.Controls.Add(this.lblN2);
            this.groupBox3.Controls.Add(this.textBoxB1);
            this.groupBox3.Location = new System.Drawing.Point(12, 315);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(523, 159);
            this.groupBox3.TabIndex = 27;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Расчётные параметры";
            // 
            // groupBoxNotifications
            // 
            this.groupBoxNotifications.Controls.Add(this.richTextBoxNotifications);
            this.groupBoxNotifications.Location = new System.Drawing.Point(541, 552);
            this.groupBoxNotifications.Name = "groupBoxNotifications";
            this.groupBoxNotifications.Size = new System.Drawing.Size(779, 219);
            this.groupBoxNotifications.TabIndex = 28;
            this.groupBoxNotifications.TabStop = false;
            this.groupBoxNotifications.Text = "Уведомления";
            // 
            // richTextBoxNotifications
            // 
            this.richTextBoxNotifications.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.richTextBoxNotifications.ForeColor =
                System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.richTextBoxNotifications.Location =
                new System.Drawing.Point(6, 25);
            this.richTextBoxNotifications.Name = "richTextBoxNotifications";
            this.richTextBoxNotifications.ReadOnly = true;
            this.richTextBoxNotifications.Size = new System.Drawing.Size(767, 188);
            this.richTextBoxNotifications.TabIndex = 0;
            this.richTextBoxNotifications.Text = "";
            // 
            // checkBoxFillet
            // 
            this.checkBoxFillet.AutoSize = true;
            this.checkBoxFillet.Location = new System.Drawing.Point(10, 36);
            this.checkBoxFillet.Name = "checkBoxFillet";
            this.checkBoxFillet.Size = new System.Drawing.Size(172, 24);
            this.checkBoxFillet.TabIndex = 29;
            this.checkBoxFillet.Text = "Скругление рёбер";
            this.checkBoxFillet.UseVisualStyleBackColor = true;
            // 
            // checkBoxLegs
            // 
            this.checkBoxLegs.AutoSize = true;
            this.checkBoxLegs.Location = new System.Drawing.Point(10, 66);
            this.checkBoxLegs.Name = "checkBoxLegs";
            this.checkBoxLegs.Size = new System.Drawing.Size(153, 24);
            this.checkBoxLegs.TabIndex = 30;
            this.checkBoxLegs.Text = "Опорные ножки";
            this.checkBoxLegs.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.textBoxLegHeight);
            this.groupBox4.Controls.Add(this.textBoxFilletRadius);
            this.groupBox4.Controls.Add(this.checkBoxFillet);
            this.groupBox4.Controls.Add(this.checkBoxLegs);
            this.groupBox4.Location = new System.Drawing.Point(12, 480);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(517, 100);
            this.groupBox4.TabIndex = 31;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Дополнительные параметры";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(313, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 20);
            this.label8.TabIndex = 34;
            this.label8.Text = "2 - 7мм";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(313, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 20);
            this.label7.TabIndex = 33;
            this.label7.Text = "2 - 10мм";
            // 
            // textBoxLegHeight
            // 
            this.textBoxLegHeight.Enabled = false;
            this.textBoxLegHeight.Location = new System.Drawing.Point(185, 68);
            this.textBoxLegHeight.Name = "textBoxLegHeight";
            this.textBoxLegHeight.Size = new System.Drawing.Size(122, 26);
            this.textBoxLegHeight.TabIndex = 32;
            this.textBoxLegHeight.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxLegHeight.Leave +=
                new System.EventHandler(this.ParameterField_Changed);
            // 
            // textBoxFilletRadius
            // 
            this.textBoxFilletRadius.Enabled = false;
            this.textBoxFilletRadius.Location = new System.Drawing.Point(185, 36);
            this.textBoxFilletRadius.Name = "textBoxFilletRadius";
            this.textBoxFilletRadius.Size = new System.Drawing.Size(122, 26);
            this.textBoxFilletRadius.TabIndex = 31;
            this.textBoxFilletRadius.KeyPress +=
                new System.Windows.Forms.KeyPressEventHandler(this.TextBox_OnlyDigitKeyPress);
            this.textBoxFilletRadius.Leave +=
                new System.EventHandler(this.ParameterField_Changed);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1332, 777);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBoxNotifications);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonBuild);
            this.Name = "Form1";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Компьютерная аудиоколонка";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBoxNotifications.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TextBox textBoxH;
        private System.Windows.Forms.TextBox textBoxW;
        private System.Windows.Forms.TextBox textBoxD2;
        private System.Windows.Forms.TextBox textBoxD1;
        private System.Windows.Forms.TextBox textBoxT;
        private System.Windows.Forms.TextBox textBoxD;
        private System.Windows.Forms.Label lblLimitH;
        private System.Windows.Forms.Label lblLimitW;
        private System.Windows.Forms.Label lblLimitD;
        private System.Windows.Forms.Label lblLimitT;
        private System.Windows.Forms.Label lblLimitD1;
        private System.Windows.Forms.Label lblLimitD2;
        private System.Windows.Forms.Label lblB1;
        private System.Windows.Forms.Label lblB2;
        private System.Windows.Forms.Label lblN2;
        private System.Windows.Forms.Button buttonBuild;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxB1;
        private System.Windows.Forms.TextBox textBoxB2;
        private System.Windows.Forms.TextBox textBoxN2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBoxNotifications;
        private System.Windows.Forms.RichTextBox richTextBoxNotifications;
        private System.Windows.Forms.CheckBox checkBoxFillet;
        private System.Windows.Forms.CheckBox checkBoxLegs;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxLegHeight;
        private System.Windows.Forms.TextBox textBoxFilletRadius;
    }
}