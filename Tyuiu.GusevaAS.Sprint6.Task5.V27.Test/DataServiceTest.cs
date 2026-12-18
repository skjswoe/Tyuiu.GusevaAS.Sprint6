using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.GusevaAS.Sprint6.Task5.V27.Lib;

namespace Tyuiu.GusevaAS.Sprint6.Task5.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint6\Tyuiu.GusevaAS.Sprint6.Task5.V27\bin\Debug\net8.0-windows\InPutDataFileTask5V27.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            Assert.IsTrue(fileExists);
        }

        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = @"C:\Users\alice\source\repos\Tyuiu.GusevaAS.Sprint6\Tyuiu.GusevaAS.Sprint6.Task5.V27\bin\Debug\net8.0-windows\InPutDataFileTask5V27.txt";
            DataService ds = new DataService();

            double[] actual = ds.LoadFromDataFile(path);
            double[] expected =
            {
                -17, 12, -14.32, -7.84, 12.89, -1.57, -3.64, -13.26,
                -8.91, -17.77, -9, 13.83, 12.76, 8.86, -1.49, -7
            };

            CollectionAssert.AreEqual(expected, actual);
        }
    }
}
