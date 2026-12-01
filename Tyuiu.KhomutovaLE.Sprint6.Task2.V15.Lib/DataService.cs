using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KhomutovaLE.Sprint6.Task2.V15.Lib
{
    public class DataService : ISprint6Task2V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int i = startValue; i <= stopValue; i++)
            {
                
                res[i - startValue] = Math.Round((2.0 * Math.Sin(i)) / (3.0 * i + 1.2) + Math.Cos(i) - 7.0 * i * 2.0, 2);
            }
            return res;
        }
    }
}
