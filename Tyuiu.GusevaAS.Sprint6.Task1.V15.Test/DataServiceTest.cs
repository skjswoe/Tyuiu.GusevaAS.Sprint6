using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GusevaAS.Sprint6.Task1.V15.Lib;

namespace Tyuiu.GusevaAS.Sprint6.Task1.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            int len = (stopValue - startValue) + 1;
            double[] valueWaitArray = new double[len];

            valueWaitArray[0] = -55.59;
            valueWaitArray[1] = -34.14;
            valueWaitArray[2] = -2.73;
            valueWaitArray[3] = -19.58;
            valueWaitArray[4] = -7.78;
            valueWaitArray[5] = 0.57;
            valueWaitArray[6] = -7.61;
            valueWaitArray[7] = -20.14;
            valueWaitArray[8] = -3.51;
            valueWaitArray[9] = 38.12;
            valueWaitArray[10] = 59.59;

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
