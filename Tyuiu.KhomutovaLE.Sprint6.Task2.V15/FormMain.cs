using Tyuiu.KhomutovaLE.Sprint6.Task2.V15.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task2.V15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void textBoxStartNum_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxStopNum_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStartNum_KLE.Text);
                int stop = Convert.ToInt32(textBoxStopNum_KLE.Text);

                double[] array = ds.GetMassFunction(start, stop);
                string str;

                this.chartGetFunc_KLE.Titles.Add("График заданной функции:");
                this.chartGetFunc_KLE.ChartAreas[0].AxisX.Title = "Ось Х";
                this.chartGetFunc_KLE.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i < array.Length; i++)
                {
                    this.dataGridView_KLE.Rows.Add(Convert.ToString(start), Convert.ToString(array[i]));

                    this.chartGetFunc_KLE.Series[0].Points.AddXY(start, array[i]);
                    start++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "ОШибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonViewInfo_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chartGetFunc_KLE_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView_KLE_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonGetRes_KLE_MouseEnter(object sender, EventArgs e)
        {
            buttonGetRes_KLE.BackColor = Color.White;
        }

        private void buttonGetRes_KLE_MouseLeave(object sender, EventArgs e)
        {
            buttonGetRes_KLE.BackColor = Color.MistyRose;
        }
    }
}
