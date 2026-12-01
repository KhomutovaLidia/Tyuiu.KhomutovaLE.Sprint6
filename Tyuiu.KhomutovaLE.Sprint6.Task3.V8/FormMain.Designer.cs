namespace Tyuiu.KhomutovaLE.Sprint6.Task3.V8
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
            groupBox1 = new GroupBox();
            dataGridViewTask_KLE = new DataGridView();
            textBox2 = new TextBox();
            groupBox2 = new GroupBox();
            dataGridViewRes_KLE = new DataGridView();
            textBox1 = new TextBox();
            buttonGetInfo_KLE = new Button();
            buttonGetRes_KLE = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_KLE).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_KLE).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridViewTask_KLE);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Location = new Point(10, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(322, 426);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Условие";
            // 
            // dataGridViewTask_KLE
            // 
            dataGridViewTask_KLE.AllowUserToAddRows = false;
            dataGridViewTask_KLE.AllowUserToDeleteRows = false;
            dataGridViewTask_KLE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTask_KLE.ColumnHeadersVisible = false;
            dataGridViewTask_KLE.Location = new Point(19, 191);
            dataGridViewTask_KLE.Name = "dataGridViewTask_KLE";
            dataGridViewTask_KLE.ReadOnly = true;
            dataGridViewTask_KLE.RowHeadersVisible = false;
            dataGridViewTask_KLE.RowHeadersWidth = 51;
            dataGridViewTask_KLE.Size = new Size(275, 219);
            dataGridViewTask_KLE.TabIndex = 1;
            dataGridViewTask_KLE.CellContentClick += dataGridViewTask_KLE_CellContentClick;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Location = new Point(6, 26);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(310, 177);
            textBox2.TabIndex = 0;
            textBox2.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в четвертой строке на 0.\r\n-10  10  -7  19   6\r\n  15 -13 -19   9   1\r\n -20 -15  -6   8  -4\r\n  10  18  -5   9  -6\r\n  16 -10   4  15  16";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridViewRes_KLE);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Location = new Point(338, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(318, 365);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод данных";
            // 
            // dataGridViewRes_KLE
            // 
            dataGridViewRes_KLE.AllowUserToAddRows = false;
            dataGridViewRes_KLE.AllowUserToDeleteRows = false;
            dataGridViewRes_KLE.ColumnHeadersHeight = 29;
            dataGridViewRes_KLE.ColumnHeadersVisible = false;
            dataGridViewRes_KLE.Location = new Point(16, 53);
            dataGridViewRes_KLE.Name = "dataGridViewRes_KLE";
            dataGridViewRes_KLE.ReadOnly = true;
            dataGridViewRes_KLE.RowHeadersVisible = false;
            dataGridViewRes_KLE.RowHeadersWidth = 51;
            dataGridViewRes_KLE.Size = new Size(284, 288);
            dataGridViewRes_KLE.TabIndex = 0;
            dataGridViewRes_KLE.CellContentClick += dataGridViewRes_KLE_CellContentClick;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(16, 26);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(261, 20);
            textBox1.TabIndex = 0;
            textBox1.Text = "Результат:";
            // 
            // buttonGetInfo_KLE
            // 
            buttonGetInfo_KLE.Location = new Point(375, 394);
            buttonGetInfo_KLE.Name = "buttonGetInfo_KLE";
            buttonGetInfo_KLE.Size = new Size(46, 42);
            buttonGetInfo_KLE.TabIndex = 2;
            buttonGetInfo_KLE.Text = "?";
            buttonGetInfo_KLE.UseVisualStyleBackColor = true;
            buttonGetInfo_KLE.Click += buttonGetInfo_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.Location = new Point(447, 393);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(188, 43);
            buttonGetRes_KLE.TabIndex = 3;
            buttonGetRes_KLE.Text = "Выполнить";
            buttonGetRes_KLE.UseVisualStyleBackColor = true;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            // 
            // FormMain
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(668, 450);
            Controls.Add(buttonGetRes_KLE);
            Controls.Add(buttonGetInfo_KLE);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTask_KLE).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRes_KLE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox2;
        private GroupBox groupBox2;
        private TextBox textBox1;
        private DataGridView dataGridViewTask_KLE;
        private DataGridView dataGridViewRes_KLE;
        private Button buttonGetInfo_KLE;
        private Button buttonGetRes_KLE;
    }
}
