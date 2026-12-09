using Tyuiu.MotorinDA.Sprint3.Task5.V27.Lib;

namespace Tyuiu.MotorinDA.Sprint3.Task5.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [DataTestMethod]
        [DataRow(2, 1, 1, 3, 10, -1495.954)]
        [DataRow(1, 2, 3, 3, 3, -6.061)]
        public void GetSumSumSeries_ReturnsRoundedSum(int x, int startI, int startK, int stopI, int stopK, double expected)
        {
            DataService ds = new DataService();
            double result = ds.GetSumSumSeries(x, startI, startK, stopI, stopK);

            Assert.AreEqual(expected, result, 0.000001);
        }
    }
}
