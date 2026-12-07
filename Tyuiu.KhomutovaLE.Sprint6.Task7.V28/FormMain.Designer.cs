namespace Tyuiu.KhomutovaLE.Sprint6.Task7.V28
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
            buttonViewInfo_KLE = new Button();
            buttonSaveRes_KLE = new Button();
            buttonGetRes_KLE = new Button();
            buttonLoadFile_KLE = new Button();
            panel2 = new Panel();
            groupBoxViewTask_KLE = new GroupBox();
            textBoxViewTask_KLE = new TextBox();
            panel3 = new Panel();
            groupBoxViewFile_KLE = new GroupBox();
            dataGridViewGetFile_KLE = new DataGridView();
            panel4 = new Panel();
            groupBoxGetRes_KLE = new GroupBox();
            dataGridViewGetRes_KLE = new DataGridView();
            splitter1 = new Splitter();
            contextMenuStripTask_KLE = new ContextMenuStrip(components);
            toolTipGetInfo_KLE = new ToolTip(components);
            openFileDialogGetFile_KLE = new OpenFileDialog();
            saveFileDialogSaveRes_KLE = new SaveFileDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxViewTask_KLE.SuspendLayout();
            panel3.SuspendLayout();
            groupBoxViewFile_KLE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGetFile_KLE).BeginInit();
            panel4.SuspendLayout();
            groupBoxGetRes_KLE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGetRes_KLE).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonViewInfo_KLE);
            panel1.Controls.Add(buttonSaveRes_KLE);
            panel1.Controls.Add(buttonGetRes_KLE);
            panel1.Controls.Add(buttonLoadFile_KLE);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1122, 117);
            panel1.TabIndex = 0;
            // 
            // buttonViewInfo_KLE
            // 
            buttonViewInfo_KLE.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonViewInfo_KLE.Cursor = Cursors.Hand;
            buttonViewInfo_KLE.ForeColor = SystemColors.ControlText;
            buttonViewInfo_KLE.Image = (Image)resources.GetObject("buttonViewInfo_KLE.Image");
            buttonViewInfo_KLE.Location = new Point(946, 6);
            buttonViewInfo_KLE.Name = "buttonViewInfo_KLE";
            buttonViewInfo_KLE.Size = new Size(164, 105);
            buttonViewInfo_KLE.TabIndex = 3;
            toolTipGetInfo_KLE.SetToolTip(buttonViewInfo_KLE, "Нажмите, чтобы увидеть сведения о программе.");
            buttonViewInfo_KLE.UseVisualStyleBackColor = true;
            buttonViewInfo_KLE.Click += buttonViewInfo_KLE_Click;
            // 
            // buttonSaveRes_KLE
            // 
            buttonSaveRes_KLE.Cursor = Cursors.Hand;
            buttonSaveRes_KLE.Enabled = false;
            buttonSaveRes_KLE.Image = (Image)resources.GetObject("buttonSaveRes_KLE.Image");
            buttonSaveRes_KLE.Location = new Point(325, 6);
            buttonSaveRes_KLE.Name = "buttonSaveRes_KLE";
            buttonSaveRes_KLE.Size = new Size(151, 105);
            buttonSaveRes_KLE.TabIndex = 2;
            toolTipGetInfo_KLE.SetToolTip(buttonSaveRes_KLE, "\nНажмите, чтобы сохранить результат.");
            buttonSaveRes_KLE.UseVisualStyleBackColor = true;
            buttonSaveRes_KLE.Click += buttonSaveRes_KLE_Click;
            buttonSaveRes_KLE.MouseEnter += buttonSaveRes_KLE_MouseEnter;
            // 
            // buttonGetRes_KLE
            // 
            buttonGetRes_KLE.Cursor = Cursors.Hand;
            buttonGetRes_KLE.Enabled = false;
            buttonGetRes_KLE.Image = (Image)resources.GetObject("buttonGetRes_KLE.Image");
            buttonGetRes_KLE.Location = new Point(170, 6);
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.Size = new Size(149, 105);
            buttonGetRes_KLE.TabIndex = 1;
            toolTipGetInfo_KLE.SetToolTip(buttonGetRes_KLE, "\r\nНажмите, чтобы выполнить условие задания.");
            buttonGetRes_KLE.UseVisualStyleBackColor = true;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            buttonGetRes_KLE.MouseEnter += buttonGetRes_KLE_MouseEnter;
            // 
            // buttonLoadFile_KLE
            // 
            buttonLoadFile_KLE.Cursor = Cursors.Hand;
            buttonLoadFile_KLE.Image = (Image)resources.GetObject("buttonLoadFile_KLE.Image");
            buttonLoadFile_KLE.Location = new Point(14, 6);
            buttonLoadFile_KLE.Name = "buttonLoadFile_KLE";
            buttonLoadFile_KLE.Size = new Size(150, 105);
            buttonLoadFile_KLE.TabIndex = 0;
            toolTipGetInfo_KLE.SetToolTip(buttonLoadFile_KLE, "Нажмите, чтобы загрузить необходимый файл.");
            buttonLoadFile_KLE.UseVisualStyleBackColor = true;
            buttonLoadFile_KLE.Click += buttonLoadFile_KLE_Click;
            buttonLoadFile_KLE.MouseEnter += buttonLoadFile_KLE_MouseEnter;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBoxViewTask_KLE);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 117);
            panel2.Name = "panel2";
            panel2.Size = new Size(1122, 119);
            panel2.TabIndex = 1;
            // 
            // groupBoxViewTask_KLE
            // 
            groupBoxViewTask_KLE.Controls.Add(textBoxViewTask_KLE);
            groupBoxViewTask_KLE.Dock = DockStyle.Fill;
            groupBoxViewTask_KLE.Location = new Point(0, 0);
            groupBoxViewTask_KLE.Name = "groupBoxViewTask_KLE";
            groupBoxViewTask_KLE.Size = new Size(1122, 119);
            groupBoxViewTask_KLE.TabIndex = 0;
            groupBoxViewTask_KLE.TabStop = false;
            groupBoxViewTask_KLE.Text = "Условие";
            // 
            // textBoxViewTask_KLE
            // 
            textBoxViewTask_KLE.BorderStyle = BorderStyle.None;
            textBoxViewTask_KLE.Dock = DockStyle.Fill;
            textBoxViewTask_KLE.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxViewTask_KLE.Location = new Point(3, 23);
            textBoxViewTask_KLE.Multiline = true;
            textBoxViewTask_KLE.Name = "textBoxViewTask_KLE";
            textBoxViewTask_KLE.ReadOnly = true;
            textBoxViewTask_KLE.Size = new Size(1116, 93);
            textBoxViewTask_KLE.TabIndex = 0;
            textBoxViewTask_KLE.Text = resources.GetString("textBoxViewTask_KLE.Text");
            // 
            // panel3
            // 
            panel3.Controls.Add(groupBoxViewFile_KLE);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 236);
            panel3.Name = "panel3";
            panel3.Size = new Size(547, 440);
            panel3.TabIndex = 2;
            // 
            // groupBoxViewFile_KLE
            // 
            groupBoxViewFile_KLE.Controls.Add(dataGridViewGetFile_KLE);
            groupBoxViewFile_KLE.Dock = DockStyle.Fill;
            groupBoxViewFile_KLE.Location = new Point(0, 0);
            groupBoxViewFile_KLE.Name = "groupBoxViewFile_KLE";
            groupBoxViewFile_KLE.Size = new Size(547, 440);
            groupBoxViewFile_KLE.TabIndex = 0;
            groupBoxViewFile_KLE.TabStop = false;
            groupBoxViewFile_KLE.Text = "Ввод:";
            // 
            // dataGridViewGetFile_KLE
            // 
            dataGridViewGetFile_KLE.AllowUserToAddRows = false;
            dataGridViewGetFile_KLE.AllowUserToDeleteRows = false;
            dataGridViewGetFile_KLE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGetFile_KLE.ColumnHeadersVisible = false;
            dataGridViewGetFile_KLE.Dock = DockStyle.Fill;
            dataGridViewGetFile_KLE.Location = new Point(3, 23);
            dataGridViewGetFile_KLE.Name = "dataGridViewGetFile_KLE";
            dataGridViewGetFile_KLE.ReadOnly = true;
            dataGridViewGetFile_KLE.RowHeadersVisible = false;
            dataGridViewGetFile_KLE.RowHeadersWidth = 51;
            dataGridViewGetFile_KLE.ScrollBars = ScrollBars.Vertical;
            dataGridViewGetFile_KLE.Size = new Size(541, 414);
            dataGridViewGetFile_KLE.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(groupBoxGetRes_KLE);
            panel4.Controls.Add(splitter1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(547, 236);
            panel4.Name = "panel4";
            panel4.Size = new Size(575, 440);
            panel4.TabIndex = 3;
            // 
            // groupBoxGetRes_KLE
            // 
            groupBoxGetRes_KLE.Controls.Add(dataGridViewGetRes_KLE);
            groupBoxGetRes_KLE.Dock = DockStyle.Fill;
            groupBoxGetRes_KLE.Location = new Point(13, 0);
            groupBoxGetRes_KLE.Name = "groupBoxGetRes_KLE";
            groupBoxGetRes_KLE.Size = new Size(562, 440);
            groupBoxGetRes_KLE.TabIndex = 1;
            groupBoxGetRes_KLE.TabStop = false;
            groupBoxGetRes_KLE.Text = "Вывод:";
            // 
            // dataGridViewGetRes_KLE
            // 
            dataGridViewGetRes_KLE.AllowUserToAddRows = false;
            dataGridViewGetRes_KLE.AllowUserToDeleteRows = false;
            dataGridViewGetRes_KLE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGetRes_KLE.ColumnHeadersVisible = false;
            dataGridViewGetRes_KLE.Dock = DockStyle.Fill;
            dataGridViewGetRes_KLE.Location = new Point(3, 23);
            dataGridViewGetRes_KLE.Name = "dataGridViewGetRes_KLE";
            dataGridViewGetRes_KLE.ReadOnly = true;
            dataGridViewGetRes_KLE.RowHeadersVisible = false;
            dataGridViewGetRes_KLE.RowHeadersWidth = 51;
            dataGridViewGetRes_KLE.ScrollBars = ScrollBars.Vertical;
            dataGridViewGetRes_KLE.Size = new Size(556, 414);
            dataGridViewGetRes_KLE.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(13, 440);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // contextMenuStripTask_KLE
            // 
            contextMenuStripTask_KLE.ImageScalingSize = new Size(20, 20);
            contextMenuStripTask_KLE.Name = "contextMenuStripTask_KLE";
            contextMenuStripTask_KLE.Size = new Size(61, 4);
            // 
            // toolTipGetInfo_KLE
            // 
            toolTipGetInfo_KLE.ForeColor = SystemColors.Highlight;
            toolTipGetInfo_KLE.IsBalloon = true;
            toolTipGetInfo_KLE.ToolTipIcon = ToolTipIcon.Info;
            toolTipGetInfo_KLE.ToolTipTitle = "Подсказка";
            // 
            // openFileDialogGetFile_KLE
            // 
            openFileDialogGetFile_KLE.FileName = "openFileDialogGetFile_KLE";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 676);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(1140, 723);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 28 | Хомутова Л. Е.";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBoxViewTask_KLE.ResumeLayout(false);
            groupBoxViewTask_KLE.PerformLayout();
            panel3.ResumeLayout(false);
            groupBoxViewFile_KLE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGetFile_KLE).EndInit();
            panel4.ResumeLayout(false);
            groupBoxGetRes_KLE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGetRes_KLE).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Splitter splitter1;
        private Button buttonGetRes_KLE;
        private Button buttonLoadFile_KLE;
        private Button buttonViewInfo_KLE;
        private Button buttonSaveRes_KLE;
        private ContextMenuStrip contextMenuStripTask_KLE;
        private ToolTip toolTipGetInfo_KLE;
        private GroupBox groupBoxViewTask_KLE;
        private TextBox textBoxViewTask_KLE;
        private GroupBox groupBoxViewFile_KLE;
        private GroupBox groupBoxGetRes_KLE;
        private DataGridView dataGridViewGetFile_KLE;
        private DataGridView dataGridViewGetRes_KLE;
        private OpenFileDialog openFileDialogGetFile_KLE;
        private SaveFileDialog saveFileDialogSaveRes_KLE;
    }
}
