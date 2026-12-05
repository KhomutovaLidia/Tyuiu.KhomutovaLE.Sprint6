using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;

namespace Tyuiu.KhomutovaLE.Sprint6.Task5.V23.Lib
{
    public class DataService : ISprint6Task5V23
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] array = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int col = 0;
            foreach (string line in array)
            {
                double num = double.Parse(line);
                if (num < 0)
                {
                    col++;
                }
            }
            double[] res = new double[col];
            int j = 0;
            for (int i = 0; i < array.Length; i++)
            {
                double num = double.Parse(array[i]);
                if (num < 0)
                {
                    res[j] = Math.Round(num, 3);
                    j++;
                }
            }
            return res;
        }
    }
}
