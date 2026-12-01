using Tyuiu.KhomutovaLE.Sprint6.Task3.V8.Lib;

namespace Tyuiu.KhomutovaLE.Sprint6.Task3.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int[,] mtrx = { { -10,  10,  -7,  19,   6 }, 
                            {  15, -13, -19,   9,   1 },
                            { -20, -15,  -6,   8,  -4 },
                            {  10,  18,  -5,   9,  -6 },
                            {  16, -10,   4,  15,  16 }};
            int[,] res = ds.Calculate(mtrx);
            int[,] wait = { { -10,  10,  -7,  19,   6 },
                            {  15, -13, -19,   9,   1 },
                            { -20, -15,  -6,   8,  -4 },
                            {  0,  0,  -5,   9,  0 },
                            {  16, -10,   4,  15,  16 }};
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
