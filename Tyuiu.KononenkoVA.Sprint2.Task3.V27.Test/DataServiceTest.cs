using Tyuiu.KononenkoVA.Sprint2.Task3.V27.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task3.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void ValidCondition1()
        {
            double x = 1;
            double res = ds.Calculate(x);
            double wait = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidCondition2()
        {
            double x = 1;
            double res = ds.Calculate(x);
            double wait = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidCondition3()
        {
            double x = 1;
            double res = ds.Calculate(x);
            double wait = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidCondition4()
        {
            double x = 1;
            double res = ds.Calculate(x);
            double wait = ds.Calculate(x);
            Assert.AreEqual(wait, res);
        }
    }
}
