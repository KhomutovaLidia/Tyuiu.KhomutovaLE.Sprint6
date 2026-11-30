namespace Tyuiu.KhomutovaLE.Sprint6.Task1.V27
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxCheckTask_KLE = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBoxViewRes_KLE = new GroupBox();
            textBoxPrintRes_KLE = new TextBox();
            groupBox1 = new GroupBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBoxStartNum_KLE = new TextBox();
            textBoxStopNum_KLE = new TextBox();
            buttonGetInfo_KLE = new Button();
            buttonGetRes_KLE = new Button();
            groupBoxCheckTask_KLE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxViewRes_KLE.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCheckTask_KLE
            // 
            groupBoxCheckTask_KLE.Controls.Add(pictureBox1);
            groupBoxCheckTask_KLE.Location = new Point(16, 14);
            groupBoxCheckTask_KLE.Name = "groupBoxCheckTask_KLE";
            groupBoxCheckTask_KLE.Size = new Size(641, 305);
            groupBoxCheckTask_KLE.TabIndex = 0;
            groupBoxCheckTask_KLE.TabStop = false;
            groupBoxCheckTask_KLE.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(632, 249);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBoxViewRes_KLE
            // 
            groupBoxViewRes_KLE.Controls.Add(textBoxPrintRes_KLE);
            groupBoxViewRes_KLE.Location = new Point(663, 14);
            groupBoxViewRes_KLE.Name = "groupBoxViewRes_KLE";
            groupBoxViewRes_KLE.Size = new Size(293, 417);
            groupBoxViewRes_KLE.TabIndex = 1;
            groupBoxViewRes_KLE.TabStop = false;
            groupBoxViewRes_KLE.Text = "Вывод данных";
            // 
            // textBoxPrintRes_KLE
            // 
            textBoxPrintRes_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxPrintRes_KLE.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxPrintRes_KLE.ImeMode = ImeMode.NoControl;
            textBoxPrintRes_KLE.Location = new Point(8, 26);
            textBoxPrintRes_KLE.Multiline = true;
            textBoxPrintRes_KLE.Name = "textBoxPrintRes_KLE";
            textBoxPrintRes_KLE.ReadOnly = true;
            textBoxPrintRes_KLE.ScrollBars = ScrollBars.Vertical;
            textBoxPrintRes_KLE.Size = new Size(276, 375);
            textBoxPrintRes_KLE.TabIndex = 0;
            textBoxPrintRes_KLE.TextAlign = HorizontalAlignment.Center;
            textBoxPrintRes_KLE.TextChanged += textBoxPrintRes_KLE_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBoxStartNum_KLE);
            groupBox1.Controls.Add(textBoxStopNum_KLE);
            groupBox1.Location = new Point(16, 325);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(382, 104);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод данных";
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Location = new Point(176, 36);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(134, 20);
            textBox4.TabIndex = 3;
            textBox4.Text = "Конец шага:";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Location = new Point(10, 36);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(142, 20);
            textBox3.TabIndex = 2;
            textBox3.Text = "Начало шага:";
            // 
            // textBoxStartNum_KLE
            // 
            textBoxStartNum_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxStartNum_KLE.Location = new Point(10, 62);
            textBoxStartNum_KLE.Name = "textBoxStartNum_KLE";
            textBoxStartNum_KLE.Size = new Size(110, 27);
            textBoxStartNum_KLE.TabIndex = 1;
            textBoxStartNum_KLE.TextChanged += textBoxStartNum_KLE_TextChanged;
            // 
            // textBoxStopNum_KLE
            // 
            textBoxStopNum_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxStopNum_KLE.Location = new Point(176, 62);
            textBoxStopNum_KLE.Name = "textBoxStopNum_KLE";
            textBoxStopNum_KLE.Size = new Size(110, 27);
            textBoxStopNum_KLE.TabIndex = 0;
            textBoxStopNum_KLE.TextChanged += textBoxStopNum_KLE_TextChanged_1;
            // 
            // buttonGetInfo_KLE
            // 
            buttonGetInfo_KLE.BackColor = SystemColors.Info;
            buttonGetInfo_KLE.Location = new Point(404, 339);
            buttonGetInfo_KLE.Name = "buttonGetInfo_KLE";
            buttonGetInfo_KLE.Size = new Size(107, 90);
            buttonGetInfo_KLE.TabIndex = 4;
            buttonGetInfo_KLE.Text = "Справка";
            buttonGetInfo_KLE.UseVisualStyleBackColor = false;
            buttonGetInfo_KLE.Click += buttonGetInfo_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.BackColor = Color.MistyRose;
            buttonGetRes_KLE.Location = new Point(517, 339);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(140, 89);
            buttonGetRes_KLE.TabIndex = 5;
            buttonGetRes_KLE.Text = "Выполнить";
            buttonGetRes_KLE.UseVisualStyleBackColor = false;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click_1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(965, 450);
            Controls.Add(buttonGetRes_KLE);
            Controls.Add(buttonGetInfo_KLE);
            Controls.Add(groupBox1);
            Controls.Add(groupBoxViewRes_KLE);
            Controls.Add(groupBoxCheckTask_KLE);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Вариант 26 | Хомутова Л. Е.";
            Load += FormMain_Load;
            groupBoxCheckTask_KLE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxViewRes_KLE.ResumeLayout(false);
            groupBoxViewRes_KLE.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCheckTask_KLE;
        private GroupBox groupBoxViewRes_KLE;
        private GroupBox groupBox1;
        private TextBox textBoxStartNum_KLE;
        private TextBox textBoxStopNum_KLE;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBoxPrintRes_KLE;
        private Button buttonGetInfo_KLE;
        private Button buttonGetRes_KLE;
        private PictureBox pictureBox1;
        private EventHandler textBoxStopNum_KLE_TextChanged;
        private EventHandler buttonGetRes_KLE_Click;
    }
}
