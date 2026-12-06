using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;

namespace Tyuiu.KhomutovaLE.Sprint6.Task7.V28.Lib
{
    public class DataService : ISprint6Task7V28
    {
        public int[,] GetMatrix(string path)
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
                    if (i == 6)
                    {
                        if (Convert.ToInt32(array[j]) != 13)
                        {
                            mtrx[i, j] = 0;
                        }
                        else
                        {
                            mtrx[i, j] = 13;
                        }
                    }
                    else
                    {
                        mtrx[i, j] = Convert.ToInt32(array[j]);
                    }
                    
                }
            }

            return mtrx;
        }
    }
}
