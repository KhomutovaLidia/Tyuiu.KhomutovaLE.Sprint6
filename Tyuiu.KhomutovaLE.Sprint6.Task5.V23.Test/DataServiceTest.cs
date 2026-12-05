using Tyuiu.KhomutovaLE.Sprint6.Task5.V23.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task5.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = @"C:\DataSprint6\InPutDataFileTask5V23.txt";
            double[] res = ds.LoadFromDataFile(path);
            double[] wait = { -17, -14.320, -7.840, -1.570, -3.640, -13.260, -8.910, -17.770, -9, -1.490, -7 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
