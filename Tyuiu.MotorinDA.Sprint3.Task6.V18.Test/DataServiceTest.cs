using Tyuiu.MotorinDA.Sprint3.Task6.V18.Lib;

namespace Tyuiu.MotorinDA.Sprint3.Task6.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [DataTestMethod]
        [DataRow(9, 18, 95)]
        [DataRow(12, 12, 16)]
        [DataRow(10, 10, 8)]
        public void GetSumTheDivisors_SumsPositiveDivisorsBelowTen(int startValue, int stopValue, int expected)
        {
            DataService ds = new DataService();

            Assert.AreEqual(expected, ds.GetSumTheDivisors(startValue, stopValue));
        }
    }
}
