using Tyuiu.KhomutovaLE.Sprint6.Task4.V8.Lib;
using System.IO;

namespace Tyuiu.KhomutovaLE.Sprint6.Task4.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void textBoxGetNum_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxGetStart_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxGetStop_KLE_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxGetStart_KLE.Text);
                int stop = Convert.ToInt32(textBoxGetStop_KLE.Text);

                double[] array = ds.GetMassFunction(start, stop);
                string str;

                this.chartViewGr_KLE.ChartAreas[0].AxisX.Title = "Ось Х";
                this.chartViewGr_KLE.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i < array.Length; i++)
                {
                    this.chartViewGr_KLE.Series[0].Points.AddXY(start, array[i]);
                    textBoxGetNum_KLE.AppendText(Convert.ToString(array[i]) + Environment.NewLine);
                    start++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveRes_KLE_Click(object sender, EventArgs e)
        {
            try
            {
                string dirPath = Path.GetTempPath();
                string path = Path.Combine(dirPath, "OutPutFileTask4V8.txt");

                FileInfo fileInfo = new FileInfo(path);
                bool file = fileInfo.Exists;
                if (file)
                {
                    File.Delete(path);
                }
                File.WriteAllText(path, textBoxGetNum_KLE.Text);

                DialogResult dr = MessageBox.Show($"Файл {path} бфл успешно сохранен! \n Открыть его в блокноте?", "Успешно", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dr == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла" + ex, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonGetInfo_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chartViewGr_KLE_Click(object sender, EventArgs e)
        {

        }
    }
}
