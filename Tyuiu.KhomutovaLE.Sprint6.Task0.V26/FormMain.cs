using Tyuiu.KhomutovaLE.Sprint6.Task0.V26.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task0.V26
{
    public partial class FormMain : Form
    {
        public object TextBoxPrintNumber_KLE { get; private set; }

        public FormMain()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxTask_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void textBoxPrintNumber_KLE_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelpClick_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxViewResult_KLE.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBox1.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
