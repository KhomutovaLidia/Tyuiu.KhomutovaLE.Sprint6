using Tyuiu.KhomutovaLE.Sprint6.Task3.V8.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task3.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        int[,] mtrx = { { -10,  10,  -7,  19,   6 },
                            {  15, -13, -19,   9,   1 },
                            { -20, -15,  -6,   8,  -4 },
                            {  10,  18,  -5,   9,  -6 },
                            {  16, -10,   4,  15,  16 }};
        private void Form1_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetLength(0);
            int cols = mtrx.GetLength(1);

            dataGridViewTask_KLE.ColumnCount = cols;
            dataGridViewTask_KLE.RowCount = rows;
            for (int i = 0; i < cols; i++)
            {
                dataGridViewTask_KLE.Columns[i].Width = 50;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewTask_KLE.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void dataGridViewRes_KLE_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridViewTask_KLE_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] mtrxRes = ds.Calculate(mtrx);
                int rows = mtrx.GetLength(0);
                int cols = mtrx.GetLength(1);
                dataGridViewRes_KLE.ColumnCount = cols;
                dataGridViewRes_KLE.RowCount = rows;
                for (int i = 0; i < cols; i++)
                {
                    dataGridViewRes_KLE.Columns[i].Width = 50;
                }

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewRes_KLE.Rows[i].Cells[j].Value = Convert.ToString(mtrxRes[i, j]);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonGetInfo_KLE_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнила студенка группы РППб-26-1 Хомутова Лидия Евгеньевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
