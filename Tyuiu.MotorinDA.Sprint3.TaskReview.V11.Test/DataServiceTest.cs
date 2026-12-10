using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint3.TaskReview.V11.Lib;

namespace Tyuiu.MotorinDA.Sprint3.TaskReview.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsRoundedValuesForEntireRange()
        {
            DataService ds = new DataService();
            double[] expected = { 20.36, 15.42, 10.99, 7.43, 4.33, 1.00, 0.00, -8.87, -13.03, -16.53, -19.60 };

            double[] actual = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], $"x = {i - 5}");
            }
        }

        [TestMethod]
        public void GetMassFunction_ReturnsZeroWhenDenominatorIsZero()
        {
            DataService ds = new DataService();

            double[] actual = ds.GetMassFunction(1, 1);

            Assert.AreEqual(1, actual.Length);
            Assert.AreEqual(0.0, actual[0]);
        }
    }
}
