namespace Tyuiu.KhomutovaLE.Sprint6.Task5.V23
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            buttonGetInfo_KLE = new Button();
            buttonOpenFile_KLE = new Button();
            buttonGetRes_KLE = new Button();
            groupBox1 = new GroupBox();
            textBox1 = new TextBox();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            dataGridViewNum_KLE = new DataGridView();
            panel3 = new Panel();
            chartViewGr_KLE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNum_KLE).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartViewGr_KLE).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonGetInfo_KLE);
            panel1.Controls.Add(buttonOpenFile_KLE);
            panel1.Controls.Add(buttonGetRes_KLE);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1141, 127);
            panel1.TabIndex = 0;
            // 
            // buttonGetInfo_KLE
            // 
            buttonGetInfo_KLE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGetInfo_KLE.BackColor = SystemColors.Info;
            buttonGetInfo_KLE.Cursor = Cursors.Hand;
            buttonGetInfo_KLE.Location = new Point(1016, 11);
            buttonGetInfo_KLE.Name = "buttonGetInfo_KLE";
            buttonGetInfo_KLE.Size = new Size(113, 105);
            buttonGetInfo_KLE.TabIndex = 3;
            buttonGetInfo_KLE.Text = "Справка";
            buttonGetInfo_KLE.UseVisualStyleBackColor = false;
            buttonGetInfo_KLE.Click += buttonGetInfo_KLE_Click;
            // 
            // buttonOpenFile_KLE
            // 
            buttonOpenFile_KLE.BackColor = Color.FromArgb(192, 255, 192);
            buttonOpenFile_KLE.Cursor = Cursors.Hand;
            buttonOpenFile_KLE.Location = new Point(788, 12);
            buttonOpenFile_KLE.Name = "buttonOpenFile_KLE";
            buttonOpenFile_KLE.Size = new Size(118, 104);
            buttonOpenFile_KLE.TabIndex = 2;
            buttonOpenFile_KLE.Text = "Открыть файл";
            buttonOpenFile_KLE.UseVisualStyleBackColor = false;
            buttonOpenFile_KLE.Click += buttonOpenFile_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.BackColor = Color.MistyRose;
            buttonGetRes_KLE.Cursor = Cursors.Hand;
            buttonGetRes_KLE.Location = new Point(654, 12);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(128, 104);
            buttonGetRes_KLE.TabIndex = 1;
            buttonGetRes_KLE.Text = "Выполнить";
            buttonGetRes_KLE.UseVisualStyleBackColor = false;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox1);
            groupBox1.Location = new Point(5, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(643, 112);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(6, 21);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(630, 85);
            textBox1.TabIndex = 0;
            textBox1.Text = "Прочитать данные из файла InPutFileTask5V23.txt. Вывести в dataGridView. Вывести все числа, меньше 0. Построить диаграмму по этим значениям.";
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox2);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 127);
            panel2.Name = "panel2";
            panel2.Size = new Size(202, 479);
            panel2.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewNum_KLE);
            groupBox2.Dock = DockStyle.Left;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(199, 479);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // dataGridViewNum_KLE
            // 
            dataGridViewNum_KLE.AllowUserToAddRows = false;
            dataGridViewNum_KLE.AllowUserToDeleteRows = false;
            dataGridViewNum_KLE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNum_KLE.Dock = DockStyle.Left;
            dataGridViewNum_KLE.Location = new Point(3, 23);
            dataGridViewNum_KLE.Name = "dataGridViewNum_KLE";
            dataGridViewNum_KLE.ReadOnly = true;
            dataGridViewNum_KLE.RowHeadersVisible = false;
            dataGridViewNum_KLE.RowHeadersWidth = 51;
            dataGridViewNum_KLE.ScrollBars = ScrollBars.Vertical;
            dataGridViewNum_KLE.Size = new Size(190, 453);
            dataGridViewNum_KLE.TabIndex = 0;
            dataGridViewNum_KLE.CellContentClick += dataGridViewNum_KLE_CellContentClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(chartViewGr_KLE);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(202, 127);
            panel3.Name = "panel3";
            panel3.Size = new Size(939, 479);
            panel3.TabIndex = 2;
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
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartViewGr_KLE.Series.Add(series1);
            chartViewGr_KLE.Size = new Size(939, 479);
            chartViewGr_KLE.TabIndex = 1;
            chartViewGr_KLE.Text = "chart1";
            chartViewGr_KLE.Click += chartViewGr_KLE_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 606);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(1159, 653);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5 | Вариант 23 | Хомутова Л. Е.";
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNum_KLE).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartViewGr_KLE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button buttonGetInfo_KLE;
        private Button buttonOpenFile_KLE;
        private Button buttonGetRes_KLE;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartViewGr_KLE;
        private TextBox textBox1;
        private DataGridView dataGridViewNum_KLE;
    }
}
