namespace Tyuiu.KhomutovaLE.Sprint6.Task7.V28
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            textBoxViewInfo_KLE = new TextBox();
            pictureBoxVievAut_KLE = new PictureBox();
            buttonPressExit_KLE = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxVievAut_KLE).BeginInit();
            SuspendLayout();
            // 
            // textBoxViewInfo_KLE
            // 
            textBoxViewInfo_KLE.BorderStyle = BorderStyle.None;
            textBoxViewInfo_KLE.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxViewInfo_KLE.Location = new Point(271, 43);
            textBoxViewInfo_KLE.Multiline = true;
            textBoxViewInfo_KLE.Name = "textBoxViewInfo_KLE";
            textBoxViewInfo_KLE.ReadOnly = true;
            textBoxViewInfo_KLE.Size = new Size(452, 259);
            textBoxViewInfo_KLE.TabIndex = 0;
            textBoxViewInfo_KLE.Text = resources.GetString("textBoxViewInfo_KLE.Text");
            // 
            // pictureBoxVievAut_KLE
            // 
            pictureBoxVievAut_KLE.Image = (Image)resources.GetObject("pictureBoxVievAut_KLE.Image");
            pictureBoxVievAut_KLE.Location = new Point(12, 12);
            pictureBoxVievAut_KLE.Name = "pictureBoxVievAut_KLE";
            pictureBoxVievAut_KLE.Size = new Size(253, 336);
            pictureBoxVievAut_KLE.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxVievAut_KLE.TabIndex = 1;
            pictureBoxVievAut_KLE.TabStop = false;
            // 
            // buttonPressExit_KLE
            // 
            buttonPressExit_KLE.Location = new Point(554, 320);
            buttonPressExit_KLE.Name = "buttonPressExit_KLE";
            buttonPressExit_KLE.Size = new Size(166, 30);
            buttonPressExit_KLE.TabIndex = 2;
            buttonPressExit_KLE.Text = "Ок";
            buttonPressExit_KLE.UseVisualStyleBackColor = true;
            buttonPressExit_KLE.Click += buttonPressExit_KLE_Click;
            // 
            // FormAbout
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(732, 362);
            Controls.Add(buttonPressExit_KLE);
            Controls.Add(pictureBoxVievAut_KLE);
            Controls.Add(textBoxViewInfo_KLE);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxVievAut_KLE).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxViewInfo_KLE;
        private PictureBox pictureBoxVievAut_KLE;
        private Button buttonPressExit_KLE;
    }
}