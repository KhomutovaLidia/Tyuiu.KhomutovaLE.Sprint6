namespace Tyuiu.KhomutovaLE.Sprint6.Task0.V26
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
            pictureBoxTask_KLE = new PictureBox();
            groupBoxCheckTask_KLE = new GroupBox();
            textBoxTask_KLE = new TextBox();
            groupBoxReadNumber_KLE = new GroupBox();
            textBox1 = new TextBox();
            textBoxCheckTask_KLE = new TextBox();
            groupBoxPrintResult_KLE = new GroupBox();
            textBoxViewResult_KLE = new TextBox();
            textBoxReadTask_KLE = new TextBox();
            buttonHelpClick_KLE = new Button();
            buttonGetRes_KLE = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTask_KLE).BeginInit();
            groupBoxCheckTask_KLE.SuspendLayout();
            groupBoxReadNumber_KLE.SuspendLayout();
            groupBoxPrintResult_KLE.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBoxTask_KLE
            // 
            resources.ApplyResources(pictureBoxTask_KLE, "pictureBoxTask_KLE");
            pictureBoxTask_KLE.Name = "pictureBoxTask_KLE";
            pictureBoxTask_KLE.TabStop = false;
            pictureBoxTask_KLE.Click += pictureBox1_Click;
            // 
            // groupBoxCheckTask_KLE
            // 
            groupBoxCheckTask_KLE.Controls.Add(textBoxTask_KLE);
            groupBoxCheckTask_KLE.Controls.Add(pictureBoxTask_KLE);
            resources.ApplyResources(groupBoxCheckTask_KLE, "groupBoxCheckTask_KLE");
            groupBoxCheckTask_KLE.Name = "groupBoxCheckTask_KLE";
            groupBoxCheckTask_KLE.TabStop = false;
            // 
            // textBoxTask_KLE
            // 
            textBoxTask_KLE.BorderStyle = BorderStyle.None;
            textBoxTask_KLE.CausesValidation = false;
            resources.ApplyResources(textBoxTask_KLE, "textBoxTask_KLE");
            textBoxTask_KLE.Name = "textBoxTask_KLE";
            textBoxTask_KLE.ReadOnly = true;
            textBoxTask_KLE.TextChanged += textBoxTask_KLE_TextChanged;
            // 
            // groupBoxReadNumber_KLE
            // 
            groupBoxReadNumber_KLE.Controls.Add(textBox1);
            groupBoxReadNumber_KLE.Controls.Add(textBoxCheckTask_KLE);
            resources.ApplyResources(groupBoxReadNumber_KLE, "groupBoxReadNumber_KLE");
            groupBoxReadNumber_KLE.Name = "groupBoxReadNumber_KLE";
            groupBoxReadNumber_KLE.TabStop = false;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(textBox1, "textBox1");
            textBox1.Name = "textBox1";
            // 
            // textBoxCheckTask_KLE
            // 
            textBoxCheckTask_KLE.BorderStyle = BorderStyle.None;
            resources.ApplyResources(textBoxCheckTask_KLE, "textBoxCheckTask_KLE");
            textBoxCheckTask_KLE.Name = "textBoxCheckTask_KLE";
            textBoxCheckTask_KLE.ReadOnly = true;
            // 
            // groupBoxPrintResult_KLE
            // 
            groupBoxPrintResult_KLE.Controls.Add(textBoxViewResult_KLE);
            groupBoxPrintResult_KLE.Controls.Add(textBoxReadTask_KLE);
            resources.ApplyResources(groupBoxPrintResult_KLE, "groupBoxPrintResult_KLE");
            groupBoxPrintResult_KLE.Name = "groupBoxPrintResult_KLE";
            groupBoxPrintResult_KLE.TabStop = false;
            // 
            // textBoxViewResult_KLE
            // 
            textBoxViewResult_KLE.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(textBoxViewResult_KLE, "textBoxViewResult_KLE");
            textBoxViewResult_KLE.Name = "textBoxViewResult_KLE";
            textBoxViewResult_KLE.ReadOnly = true;
            textBoxViewResult_KLE.TextChanged += textBoxViewResult_KLE_TextChanged;
            // 
            // textBoxReadTask_KLE
            // 
            textBoxReadTask_KLE.BorderStyle = BorderStyle.None;
            resources.ApplyResources(textBoxReadTask_KLE, "textBoxReadTask_KLE");
            textBoxReadTask_KLE.Name = "textBoxReadTask_KLE";
            textBoxReadTask_KLE.ReadOnly = true;
            // 
            // buttonHelpClick_KLE
            // 
            resources.ApplyResources(buttonHelpClick_KLE, "buttonHelpClick_KLE");
            buttonHelpClick_KLE.Name = "buttonHelpClick_KLE";
            buttonHelpClick_KLE.UseVisualStyleBackColor = true;
            buttonHelpClick_KLE.Click += buttonHelpClick_KLE_Click;
            // 
            // buttonGetRes_KLE
            // 
            resources.ApplyResources(buttonGetRes_KLE, "buttonGetRes_KLE");
            buttonGetRes_KLE.Name = "buttonGetRes_KLE";
            buttonGetRes_KLE.UseVisualStyleBackColor = true;
            buttonGetRes_KLE.Click += buttonGetRes_KLE_Click;
            // 
            // FormMain
            // 
            AutoScaleMode = AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            Controls.Add(buttonGetRes_KLE);
            Controls.Add(buttonHelpClick_KLE);
            Controls.Add(groupBoxPrintResult_KLE);
            Controls.Add(groupBoxReadNumber_KLE);
            Controls.Add(groupBoxCheckTask_KLE);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxTask_KLE).EndInit();
            groupBoxCheckTask_KLE.ResumeLayout(false);
            groupBoxCheckTask_KLE.PerformLayout();
            groupBoxReadNumber_KLE.ResumeLayout(false);
            groupBoxReadNumber_KLE.PerformLayout();
            groupBoxPrintResult_KLE.ResumeLayout(false);
            groupBoxPrintResult_KLE.PerformLayout();
            ResumeLayout(false);
        }

        private void buttonDonePrint_KLE_Click(object sender, EventArgs e) => throw new NotImplementedException();

        private void textBoxViewResult_KLE_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox pictureBoxTask_KLE;
        private GroupBox groupBoxCheckTask_KLE;
        private GroupBox groupBoxReadNumber_KLE;
        private GroupBox groupBoxPrintResult_KLE;
        private TextBox textBoxTask_KLE;
        private TextBox textBoxViewResult_KLE;
        private TextBox textBoxReadTask_KLE;
        private TextBox textBoxCheckTask_KLE;
        private Button buttonHelpClick_KLE;
        private TextBox textBox1;
        private Button buttonGetRes_KLE;
    }
}
