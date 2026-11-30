using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KhomutovaLE.Sprint6.Task1.V27.Lib
{
    public class DataService : ISprint6Task1V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int i = startValue; i <= stopValue; i++)
            {
                if (2.0 * i - 2 == 0)
                {
                    res[i - startValue] = 0;
                }
                else
                {
                    res[i - startValue] = Math.Round(4 - 2.0 * i + (2 + Math.Cos(i)) / (2.0 * i - 2), 2);
                }
            }
            return res;
        }
    }
}
