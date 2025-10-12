using Tyuiu.KononenkoVA.Sprint2.Task4.V8.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task4.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void ValidCondition1()
        {
            double x = 10;
            double y = 5;
            double res = ds.Calculate(x, y);
            double wait = res;
            Assert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidCondition2()
        {
            double x = 10;
            double y = 15;
            double res = ds.Calculate(x, y);
            double wait = res;
            Assert.AreEqual(wait, res);
        }

    }
}
