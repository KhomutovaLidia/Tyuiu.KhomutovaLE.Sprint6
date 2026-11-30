using Tyuiu.KhomutovaLE.Sprint6.Task1.V27.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task1.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { 13.81, 11.87, 9.87, 7.74, 5.36, 2.50, 0, 0.79, -1.75, -3.78, -5.71 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
