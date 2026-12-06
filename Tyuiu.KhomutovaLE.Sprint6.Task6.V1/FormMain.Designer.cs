namespace Tyuiu.KhomutovaLE.Sprint6.Task6.V1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panel1 = new Panel();
            buttonGetInfo_KLE = new Button();
            buttonGetRes_KLE = new Button();
            buttonOpenFile_KLE = new Button();
            panel3 = new Panel();
            groupBox3 = new GroupBox();
            textBox1 = new TextBox();
            panel2 = new Panel();
            groupBoxViewFile_KLE = new GroupBox();
            textBoxViewTask_KLE = new TextBox();
            panel4 = new Panel();
            groupBox2 = new GroupBox();
            textBoxGetRes_KLE = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            toolTip1 = new ToolTip(components);
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxViewFile_KLE.SuspendLayout();
            panel4.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonGetInfo_KLE);
            panel1.Controls.Add(buttonGetRes_KLE);
            panel1.Controls.Add(buttonOpenFile_KLE);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1180, 125);
            panel1.TabIndex = 0;
            // 
            // buttonGetInfo_KLE
            // 
            buttonGetInfo_KLE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonGetInfo_KLE.Cursor = Cursors.Hand;
            buttonGetInfo_KLE.Image = (Image)resources.GetObject("buttonGetInfo_KLE.Image");
            buttonGetInfo_KLE.Location = new Point(1010, 12);
            buttonGetInfo_KLE.Name = "buttonGetInfo_KLE";
            buttonGetInfo_KLE.Size = new Size(137, 107);
            buttonGetInfo_KLE.TabIndex = 2;
            toolTip1.SetToolTip(buttonGetInfo_KLE, "Сведения\r\nИнформация о разработчике");
            buttonGetInfo_KLE.UseVisualStyleBackColor = true;
            buttonGetInfo_KLE.Click += buttonGetInfo_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.Cursor = Cursors.Hand;
            buttonGetRes_KLE.Enabled = false;
            buttonGetRes_KLE.Image = (Image)resources.GetObject("buttonGetRes_KLE.Image");
            buttonGetRes_KLE.Location = new Point(181, 12);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(150, 107);
            buttonGetRes_KLE.TabIndex = 1;
            toolTip1.SetToolTip(buttonGetRes_KLE, "Выполнить\r\nОбработка данных и выполнение условия");
            buttonGetRes_KLE.UseVisualStyleBackColor = true;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            // 
            // buttonOpenFile_KLE
            // 
            buttonOpenFile_KLE.Cursor = Cursors.Hand;
            buttonOpenFile_KLE.Image = (Image)resources.GetObject("buttonOpenFile_KLE.Image");
            buttonOpenFile_KLE.Location = new Point(12, 12);
            buttonOpenFile_KLE.Name = "buttonOpenFile_KLE";
            buttonOpenFile_KLE.Size = new Size(163, 107);
            buttonOpenFile_KLE.TabIndex = 0;
            toolTip1.SetToolTip(buttonOpenFile_KLE, "Открыть файл\r\nВыберите нужный файл для обработки\r\n\r\n");
            buttonOpenFile_KLE.UseVisualStyleBackColor = true;
            buttonOpenFile_KLE.Click += buttonOpenFile_KLE_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBox3);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 125);
            panel3.Name = "panel3";
            panel3.Size = new Size(1180, 125);
            panel3.TabIndex = 2;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(textBox1);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(0, 0);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1180, 125);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(14, 26);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(1154, 93);
            textBox1.TabIndex = 0;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(groupBoxViewFile_KLE);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 250);
            panel2.Name = "panel2";
            panel2.Size = new Size(575, 466);
            panel2.TabIndex = 3;
            // 
            // groupBoxViewFile_KLE
            // 
            groupBoxViewFile_KLE.Controls.Add(textBoxViewTask_KLE);
            groupBoxViewFile_KLE.Dock = DockStyle.Fill;
            groupBoxViewFile_KLE.Location = new Point(0, 0);
            groupBoxViewFile_KLE.Name = "groupBoxViewFile_KLE";
            groupBoxViewFile_KLE.Size = new Size(575, 466);
            groupBoxViewFile_KLE.TabIndex = 4;
            groupBoxViewFile_KLE.TabStop = false;
            groupBoxViewFile_KLE.Text = "Ввод:";
            groupBoxViewFile_KLE.Enter += groupBoxViewFile_KLE_Enter;
            // 
            // textBoxViewTask_KLE
            // 
            textBoxViewTask_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxViewTask_KLE.Dock = DockStyle.Fill;
            textBoxViewTask_KLE.Location = new Point(3, 23);
            textBoxViewTask_KLE.Multiline = true;
            textBoxViewTask_KLE.Name = "textBoxViewTask_KLE";
            textBoxViewTask_KLE.ReadOnly = true;
            textBoxViewTask_KLE.ScrollBars = ScrollBars.Vertical;
            textBoxViewTask_KLE.Size = new Size(569, 440);
            textBoxViewTask_KLE.TabIndex = 3;
            textBoxViewTask_KLE.TextChanged += textBoxViewTask_KLE_TextChanged;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Control;
            panel4.Controls.Add(groupBox2);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(575, 250);
            panel4.Name = "panel4";
            panel4.Size = new Size(605, 466);
            panel4.TabIndex = 4;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBoxGetRes_KLE);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(605, 466);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Вывод:";
            // 
            // textBoxGetRes_KLE
            // 
            textBoxGetRes_KLE.BorderStyle = BorderStyle.FixedSingle;
            textBoxGetRes_KLE.Dock = DockStyle.Fill;
            textBoxGetRes_KLE.Location = new Point(3, 23);
            textBoxGetRes_KLE.Multiline = true;
            textBoxGetRes_KLE.Name = "textBoxGetRes_KLE";
            textBoxGetRes_KLE.ReadOnly = true;
            textBoxGetRes_KLE.ScrollBars = ScrollBars.Vertical;
            textBoxGetRes_KLE.Size = new Size(599, 440);
            textBoxGetRes_KLE.TabIndex = 2;
            textBoxGetRes_KLE.TextChanged += textBoxGetRes_KLE_TextChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialogTask_KLE";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // toolTip1
            // 
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.ToolTipTitle = "Подсказка";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 716);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 1 | Хомутова Л. Е.";
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel2.ResumeLayout(false);
            groupBoxViewFile_KLE.ResumeLayout(false);
            groupBoxViewFile_KLE.PerformLayout();
            panel4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonGetInfo_KLE;
        private Button buttonGetRes_KLE;
        private Button buttonOpenFile_KLE;
        private Panel panel3;
        private GroupBox groupBox3;
        private TextBox textBox1;
        private Panel panel2;
        private Panel panel4;
        private TextBox textBoxViewTask_KLE;
        private TextBox textBoxGetRes_KLE;
        private OpenFileDialog openFileDialog1;
        private ToolTip toolTip1;
        private GroupBox groupBoxViewFile_KLE;
        private GroupBox groupBox2;
    }
}
