using Tyuiu.KhomutovaLE.Sprint6.Task2.V15.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { 70.14, 55.21, 41.05, 27.96, 15.48, 1.00, -13.06, -28.16, -42.96, -56.77, -69.83 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
