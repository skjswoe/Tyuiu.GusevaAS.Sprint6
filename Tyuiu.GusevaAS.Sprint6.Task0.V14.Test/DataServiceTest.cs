using Tyuiu.GusevaAS.Sprint6.Task0.V14.Lib;

namespace Tyuiu.GusevaAS.Sprint6.Task0.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(3);
            double wait = -0.444;
            Assert.AreEqual(wait, res);
        }
    }
}
