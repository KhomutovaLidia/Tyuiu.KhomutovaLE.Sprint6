using Tyuiu.KhomutovaLE.Sprint6.Task6.V1.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task6.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string openFilePath;
        private void buttonOpenFile_KLE_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            openFilePath = openFileDialog1.FileName;
            textBoxViewTask_KLE.Text = File.ReadAllText(openFilePath);
            groupBoxViewFile_KLE.Text = groupBoxViewFile_KLE.Text + " " + openFileDialog1.FileName;
            buttonGetRes_KLE.Enabled = true;
        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            textBoxGetRes_KLE.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonGetInfo_KLE_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
        private void textBoxViewTask_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxGetRes_KLE_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void groupBoxViewFile_KLE_Enter(object sender, EventArgs e)
        {

        }
    }
}
