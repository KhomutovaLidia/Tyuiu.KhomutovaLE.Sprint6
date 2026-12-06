using Tyuiu.KhomutovaLE.Sprint6.Task7.V28.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task7.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            openFileDialogGetFile_KLE.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogSaveRes_KLE.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }
        DataService ds = new DataService();
        string openFilePath;
        int rows;
        int cols;
        public int[,] GetFileMatrix(string path)
        {
            string file = File.ReadAllText(path);

            file = file.Replace('\n', '\r');
            string[] lines = file.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int col = lines[0].Split(';').Length;
            int[,] mtrx = new int[rows, col];

            for (int i = 0; i < rows; i++)
            {
                string[] array = lines[i].Split(';');
                for (int j = 0; j < col; j++)
                {
                    mtrx[i, j] = Convert.ToInt32(array[j]);
                }
            }
            return mtrx;
        }
        private void buttonViewInfo_KLE_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void buttonLoadFile_KLE_Click(object sender, EventArgs e)
        {
            openFileDialogGetFile_KLE.ShowDialog();
            openFilePath = openFileDialogGetFile_KLE.FileName;

            int[,] mtrx = GetFileMatrix(openFilePath);
            rows = mtrx.GetLength(0);
            cols = mtrx.GetLength(1);
            dataGridViewGetFile_KLE.ColumnCount = cols;
            dataGridViewGetFile_KLE.RowCount = rows;
            for (int i = 0; i < cols; i++)
            {
                dataGridViewGetFile_KLE.Columns[i].Width = 50;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewGetFile_KLE.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }

                groupBoxViewFile_KLE.Text = groupBoxViewFile_KLE.Text + " " + openFileDialogGetFile_KLE.FileName;
                buttonGetRes_KLE.Enabled = true;
            }
        }

        private void buttonGetRes_KLE_Click(object sender, EventArgs e)
        {
            int[,] mtrx = ds.GetMatrix(openFilePath);
            dataGridViewGetRes_KLE.ColumnCount = cols;
            dataGridViewGetRes_KLE.RowCount = rows;
            for (int i = 0; i < cols; i++)
            {
                dataGridViewGetRes_KLE.Columns[i].Width = 50;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewGetRes_KLE.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
                buttonSaveRes_KLE.Enabled = true;
            }
        }

        private void buttonSaveRes_KLE_Click(object sender, EventArgs e)
        {
            saveFileDialogSaveRes_KLE.FileName = "OutPutFileTask7.csv";
            saveFileDialogSaveRes_KLE.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogSaveRes_KLE.ShowDialog();

            string path = saveFileDialogSaveRes_KLE.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool file = fileInfo.Exists;
            if (file)
            {
                File.Delete(path);
            }

            string str = "";
            for (int i = 0 ; i < rows; i++)
            {
                for (int j = 0 ; j < cols; j++)
                {
                    if (j != cols - 1)
                    {
                        str += dataGridViewGetRes_KLE.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str += dataGridViewGetRes_KLE.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }

            DialogResult dr = MessageBox.Show($"Файл {path} был успешно сохранен! \nОткрыть его в блокноте?", "Успешно", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (dr == DialogResult.Yes)
            {
                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = path;
                txt.Start();
            }
        }

        private void buttonLoadFile_KLE_MouseEnter(object sender, EventArgs e)
        {
            toolTipGetInfo_KLE.ToolTipTitle = "Открыть файл";
        }
        private void buttonGetRes_KLE_MouseEnter(object sender, EventArgs e)
        {
            toolTipGetInfo_KLE.ToolTipTitle = "Выполнить";
        }
        private void buttonSaveRes_KLE_MouseEnter(object sender, EventArgs e)
        {
            toolTipGetInfo_KLE.ToolTipTitle = "Сохранить";
        }
    }
}
