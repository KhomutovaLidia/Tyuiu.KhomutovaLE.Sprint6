using Tyuiu.KhomutovaLE.Sprint6.Task5.V23.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task5.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V23.txt";

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            dataGridViewNum_KLE.ColumnCount = 2;
            dataGridViewNum_KLE.Columns[0].Width = 50;
            dataGridViewNum_KLE.Columns[1].Width = 70;

            this.chartViewGr_KLE.ChartAreas[0].AxisX.Title = "Ось Х";
            this.chartViewGr_KLE.ChartAreas[0].AxisY.Title = "Ось Y";

            chartViewGr_KLE.Series[0].Points.Clear();

            double[] array = ds.LoadFromDataFile(path);
            for (int i = 0; i < array.Length; i++)
            {
                dataGridViewNum_KLE.Rows.Add(Convert.ToString(i), Convert.ToString(array[i]));
                chartViewGr_KLE.Series[0].Points.AddXY(i, array[i]);
            }
        }

        private void buttonOpenFile_KLE_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonGetInfo_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridViewNum_KLE_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chartViewGr_KLE_Click(object sender, EventArgs e)
        {

        }
    }
}
