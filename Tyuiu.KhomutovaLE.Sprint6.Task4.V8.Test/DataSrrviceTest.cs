using Tyuiu.KhomutovaLE.Sprint6.Task4.V8.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task4.V8.Test
{
    [TestClass]
    public sealed class DataSrrviceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { -3.40, -3.07, -3.14, -2.62, -1.07, 1.00, 2.61, 3.20, 3.15, 3.42, 4.68 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
