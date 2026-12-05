using Tyuiu.KhomutovaLE.Sprint6.Task6.V1.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task6.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = @"C:\DataSprint6\InPutDataFileTask6V1.txt";
            string res = ds.CollectTextFromFile(path);
            string wait = "ainUD JnYbSEpE xRh rnAUGAubeiX phe";
            Assert.AreEqual(wait, res);
        }
    }
}
