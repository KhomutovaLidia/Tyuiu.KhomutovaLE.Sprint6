namespace Tyuiu.KhomutovaLE.Sprint6.Task2.V15
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBoxStartNum_KLE = new TextBox();
            textBoxStopNum_KLE = new TextBox();
            buttonViewInfo_KLE = new Button();
            buttonGetRes_KLE = new Button();
            groupBox3 = new GroupBox();
            dataGridView_KLE = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            chartGetFunc_KLE = new System.Windows.Forms.DataVisualization.Charting.Chart();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_KLE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartGetFunc_KLE).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(11, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(652, 316);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(4, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(647, 235);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox4);
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBoxStartNum_KLE);
            groupBox2.Controls.Add(textBoxStopNum_KLE);
            groupBox2.Location = new Point(10, 334);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(382, 104);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ввод данных";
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
            textBoxStartNum_KLE.Location = new Point(10, 62);
            textBoxStartNum_KLE.Name = "textBoxStartNum_KLE";
            textBoxStartNum_KLE.Size = new Size(100, 27);
            textBoxStartNum_KLE.TabIndex = 4;
            textBoxStartNum_KLE.TextChanged += textBoxStartNum_KLE_TextChanged;
            // 
            // textBoxStopNum_KLE
            // 
            textBoxStopNum_KLE.Location = new Point(176, 62);
            textBoxStopNum_KLE.Name = "textBoxStopNum_KLE";
            textBoxStopNum_KLE.Size = new Size(100, 27);
            textBoxStopNum_KLE.TabIndex = 5;
            textBoxStopNum_KLE.TextChanged += textBoxStopNum_KLE_TextChanged;
            // 
            // buttonViewInfo_KLE
            // 
            buttonViewInfo_KLE.BackColor = SystemColors.Info;
            buttonViewInfo_KLE.Location = new Point(407, 354);
            buttonViewInfo_KLE.Name = "buttonViewInfo_KLE";
            buttonViewInfo_KLE.Size = new Size(100, 72);
            buttonViewInfo_KLE.TabIndex = 8;
            buttonViewInfo_KLE.Text = "Справка";
            buttonViewInfo_KLE.UseVisualStyleBackColor = false;
            buttonViewInfo_KLE.Click += buttonViewInfo_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.BackColor = Color.MistyRose;
            buttonGetRes_KLE.Location = new Point(513, 356);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(150, 70);
            buttonGetRes_KLE.TabIndex = 9;
            buttonGetRes_KLE.Text = "Выполнить";
            buttonGetRes_KLE.UseVisualStyleBackColor = false;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            buttonGetRes_KLE.MouseEnter += buttonGetRes_KLE_MouseEnter;
            buttonGetRes_KLE.MouseLeave += buttonGetRes_KLE_MouseLeave;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView_KLE);
            groupBox3.Controls.Add(chartGetFunc_KLE);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Location = new Point(686, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(661, 426);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Вывод данных";
            // 
            // dataGridView_KLE
            // 
            dataGridView_KLE.AllowUserToAddRows = false;
            dataGridView_KLE.AllowUserToDeleteRows = false;
            dataGridView_KLE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_KLE.Columns.AddRange(new DataGridViewColumn[] { X, Column1 });
            dataGridView_KLE.Location = new Point(14, 41);
            dataGridView_KLE.Name = "dataGridView_KLE";
            dataGridView_KLE.ReadOnly = true;
            dataGridView_KLE.RowHeadersVisible = false;
            dataGridView_KLE.RowHeadersWidth = 51;
            dataGridView_KLE.Size = new Size(181, 368);
            dataGridView_KLE.TabIndex = 2;
            dataGridView_KLE.CellContentClick += dataGridView_KLE_CellContentClick;
            // 
            // X
            // 
            X.HeaderText = "X";
            X.MinimumWidth = 6;
            X.Name = "X";
            X.ReadOnly = true;
            X.Width = 70;
            // 
            // Column1
            // 
            Column1.HeaderText = "F(X)";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 70;
            // 
            // chartGetFunc_KLE
            // 
            chartArea1.Name = "ChartArea1";
            chartGetFunc_KLE.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartGetFunc_KLE.Legends.Add(legend1);
            chartGetFunc_KLE.Location = new Point(201, 41);
            chartGetFunc_KLE.Name = "chartGetFunc_KLE";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartGetFunc_KLE.Series.Add(series1);
            chartGetFunc_KLE.Size = new Size(427, 368);
            chartGetFunc_KLE.TabIndex = 1;
            chartGetFunc_KLE.Text = "chart1";
            chartGetFunc_KLE.Click += chartGetFunc_KLE_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(14, 18);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(121, 20);
            textBox1.TabIndex = 0;
            textBox1.Text = "Результат:";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1359, 450);
            Controls.Add(groupBox3);
            Controls.Add(buttonGetRes_KLE);
            Controls.Add(buttonViewInfo_KLE);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2 | Вариант 15 | Хомутова Л. Е.";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_KLE).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartGetFunc_KLE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBoxStartNum_KLE;
        private TextBox textBoxStopNum_KLE;
        private PictureBox pictureBox1;
        private Button buttonViewInfo_KLE;
        private Button buttonGetRes_KLE;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGetFunc_KLE;
        private DataGridView dataGridView_KLE;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn Column1;
    }
}
