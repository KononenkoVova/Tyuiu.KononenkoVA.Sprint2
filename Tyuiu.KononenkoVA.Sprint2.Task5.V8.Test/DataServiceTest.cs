using Tyuiu.KononenkoVA.Sprint2.Task5.V8.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task5.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            {
                int m = 4;
                int n = 1;
                DataService ds = new DataService();
                Assert.AreEqual("31.03", ds.FindDateOfPreviousDay(m, n));
            }
        }
    }
}
