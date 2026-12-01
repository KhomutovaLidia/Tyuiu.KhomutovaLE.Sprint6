using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KhomutovaLE.Sprint6.Task3.V8.Lib
{
    public class DataService : ISprint6Task3V8
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] mtrx = matrix;
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (i == 3)
                    {
                        if (mtrx[i, j] % 2 == 0)
                        {
                            mtrx[i, j] = 0;
                        }
                    }
                }
            }
            return mtrx;
        }
    }
}
