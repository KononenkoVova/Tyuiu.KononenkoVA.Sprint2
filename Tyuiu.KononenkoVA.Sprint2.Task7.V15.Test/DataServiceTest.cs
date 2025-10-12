using Microsoft.Testing.Platform.Requests;
using Tyuiu.KononenkoVA.Sprint2.Task7.V15.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double x = 1;
            double y = 2;
            bool res = false;
            Assert.AreEqual(res, ds.CheckDotInShadedArea(x,y));
        }
    }
}
