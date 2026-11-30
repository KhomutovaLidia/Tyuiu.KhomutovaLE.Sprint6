using Tyuiu.KhomutovaLE.Sprint6.Task0.V26.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task0.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = 0.769;
            Assert.AreEqual(wait, res);
        }
    }
}
