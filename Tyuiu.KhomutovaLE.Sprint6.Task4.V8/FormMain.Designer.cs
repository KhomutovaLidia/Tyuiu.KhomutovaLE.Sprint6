namespace Tyuiu.KhomutovaLE.Sprint6.Task4.V8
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            textBoxGetNum_KLE = new TextBox();
            chartViewGr_KLE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonGetRes_KLE = new Button();
            buttonSaveRes_KLE = new Button();
            buttonGetInfo_KLE = new Button();
            groupBox3 = new GroupBox();
            textBoxGetStop_KLE = new TextBox();
            textBoxGetStart_KLE = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            splitter1 = new Splitter();
            splitter2 = new Splitter();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartViewGr_KLE).BeginInit();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(6, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(665, 140);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(6, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(277, 84);
            textBox1.TabIndex = 1;
            textBox1.Text = "Произвести табуляцию функции и внести значения в файл.\r\n";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(307, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(356, 47);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxGetNum_KLE);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(299, 728);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод ";
            // 
            // textBoxGetNum_KLE
            // 
            textBoxGetNum_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxGetNum_KLE.Dock = DockStyle.Fill;
            textBoxGetNum_KLE.Location = new Point(3, 23);
            textBoxGetNum_KLE.Multiline = true;
            textBoxGetNum_KLE.Name = "textBoxGetNum_KLE";
            textBoxGetNum_KLE.ScrollBars = ScrollBars.Vertical;
            textBoxGetNum_KLE.Size = new Size(293, 702);
            textBoxGetNum_KLE.TabIndex = 0;
            textBoxGetNum_KLE.TextChanged += textBoxGetNum_KLE_TextChanged;
            // 
            // chartViewGr_KLE
            // 
            chartArea1.Name = "ChartArea1";
            chartViewGr_KLE.ChartAreas.Add(chartArea1);
            chartViewGr_KLE.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartViewGr_KLE.Legends.Add(legend1);
            chartViewGr_KLE.Location = new Point(0, 0);
            chartViewGr_KLE.Name = "chartViewGr_KLE";
            chartViewGr_KLE.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartViewGr_KLE.Series.Add(series1);
            chartViewGr_KLE.Size = new Size(1625, 574);
            chartViewGr_KLE.TabIndex = 2;
            chartViewGr_KLE.Text = "chart1";
            title1.Font = new Font("ГОСТ тип А", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            title1.ForeColor = Color.DarkOliveGreen;
            title1.Name = "График заданной функции";
            title1.Text = "График заданной функции";
            chartViewGr_KLE.Titles.Add(title1);
            chartViewGr_KLE.Click += chartViewGr_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.BackColor = Color.MistyRose;
            buttonGetRes_KLE.Location = new Point(1088, 29);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(148, 100);
            buttonGetRes_KLE.TabIndex = 3;
            buttonGetRes_KLE.Text = "Выполнить";
            buttonGetRes_KLE.UseVisualStyleBackColor = false;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            // 
            // buttonSaveRes_KLE
            // 
            buttonSaveRes_KLE.BackColor = Color.FromArgb(192, 255, 192);
            buttonSaveRes_KLE.Location = new Point(1242, 29);
            buttonSaveRes_KLE.Name = "buttonSaveRes_KLE";
            buttonSaveRes_KLE.Size = new Size(142, 100);
            buttonSaveRes_KLE.TabIndex = 4;
            buttonSaveRes_KLE.Text = "Сохранить";
            buttonSaveRes_KLE.UseVisualStyleBackColor = false;
            buttonSaveRes_KLE.Click += buttonSaveRes_KLE_Click;
            // 
            // buttonGetInfo_KLE
            // 
            buttonGetInfo_KLE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGetInfo_KLE.BackColor = SystemColors.Info;
            buttonGetInfo_KLE.Location = new Point(1491, 29);
            buttonGetInfo_KLE.Name = "buttonGetInfo_KLE";
            buttonGetInfo_KLE.Size = new Size(122, 100);
            buttonGetInfo_KLE.TabIndex = 5;
            buttonGetInfo_KLE.Text = "Справка";
            buttonGetInfo_KLE.UseVisualStyleBackColor = false;
            buttonGetInfo_KLE.Click += buttonGetInfo_KLE_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBoxGetStop_KLE);
            groupBox3.Controls.Add(textBoxGetStart_KLE);
            groupBox3.Controls.Add(textBox4);
            groupBox3.Controls.Add(textBox3);
            groupBox3.Location = new Point(677, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(383, 140);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ввод значений";
            // 
            // textBoxGetStop_KLE
            // 
            textBoxGetStop_KLE.Location = new Point(200, 78);
            textBoxGetStop_KLE.Name = "textBoxGetStop_KLE";
            textBoxGetStop_KLE.Size = new Size(119, 27);
            textBoxGetStop_KLE.TabIndex = 3;
            textBoxGetStop_KLE.TextChanged += textBoxGetStop_KLE_TextChanged;
            // 
            // textBoxGetStart_KLE
            // 
            textBoxGetStart_KLE.Location = new Point(14, 78);
            textBoxGetStart_KLE.Name = "textBoxGetStart_KLE";
            textBoxGetStart_KLE.Size = new Size(119, 27);
            textBoxGetStart_KLE.TabIndex = 2;
            textBoxGetStart_KLE.TextChanged += textBoxGetStart_KLE_TextChanged;
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Location = new Point(200, 45);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(123, 20);
            textBox4.TabIndex = 1;
            textBox4.Text = "Конец шага";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Location = new Point(14, 45);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(119, 20);
            textBox3.TabIndex = 0;
            textBox3.Text = "Начало шага:";
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox2);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(299, 728);
            panel1.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox3);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(buttonSaveRes_KLE);
            panel2.Controls.Add(buttonGetInfo_KLE);
            panel2.Controls.Add(buttonGetRes_KLE);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(299, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1625, 154);
            panel2.TabIndex = 8;
            // 
            // panel3
            // 
            panel3.Controls.Add(splitter2);
            panel3.Controls.Add(chartViewGr_KLE);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(299, 154);
            panel3.Name = "panel3";
            panel3.Size = new Size(1625, 574);
            panel3.TabIndex = 9;
            // 
            // splitter1
            // 
            splitter1.Dock = DockStyle.Right;
            splitter1.Location = new Point(1920, 154);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 574);
            splitter1.TabIndex = 10;
            splitter1.TabStop = false;
            // 
            // splitter2
            // 
            splitter2.Location = new Point(0, 0);
            splitter2.Name = "splitter2";
            splitter2.Size = new Size(4, 574);
            splitter2.TabIndex = 3;
            splitter2.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 728);
            Controls.Add(splitter1);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(1588, 775);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 8 | Хомутова Л. Е.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartViewGr_KLE).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartViewGr_KLE;
        private Button buttonGetRes_KLE;
        private Button buttonSaveRes_KLE;
        private Button buttonGetInfo_KLE;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private TextBox textBoxGetNum_KLE;
        private TextBox textBoxGetStop_KLE;
        private TextBox textBoxGetStart_KLE;
        private TextBox textBox4;
        private TextBox textBox3;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Splitter splitter1;
        private Splitter splitter2;
    }
}
