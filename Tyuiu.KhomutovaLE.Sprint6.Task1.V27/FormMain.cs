using Tyuiu.KhomutovaLE.Sprint6.Task1.V27.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task1.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void buttonGetRes_KLE_Click_1(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStartNum_KLE.Text);
                int stop = Convert.ToInt32(textBoxStopNum_KLE.Text);

                string strLine;

                int len = ds.GetMassFunction(start, stop).Length;

                double[] array = ds.GetMassFunction(start, stop);

                textBoxPrintRes_KLE.Text = "";
                textBoxPrintRes_KLE.AppendText("+---------+---------+" + Environment.NewLine);
                textBoxPrintRes_KLE.AppendText("+    X    +   F(X)  +" + Environment.NewLine);
                textBoxPrintRes_KLE.AppendText("+---------+---------+" + Environment.NewLine);

                for (int i = 0; i < len; i++)
                {
                    strLine = String.Format("|{0,5:d}    |  {1, 5:f2}  |", start, array[i]);
                    textBoxPrintRes_KLE.AppendText(strLine + Environment.NewLine);
                    start++;
                }
                textBoxPrintRes_KLE.AppendText("+---------+---------+" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при вычислении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonGetInfo_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void textBoxStopNum_KLE_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBoxStartNum_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPrintRes_KLE_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
