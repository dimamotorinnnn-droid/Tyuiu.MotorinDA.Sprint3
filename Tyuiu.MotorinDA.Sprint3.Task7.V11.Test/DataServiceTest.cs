using Tyuiu.MotorinDA.Sprint3.Task7.V11.Lib;

namespace Tyuiu.MotorinDA.Sprint3.Task7.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void GetMassFunction_ReturnsRoundedValuesForEntireRange()
        {
            DataService ds = new DataService();
            double[] expected = { 20.36, 15.42, 10.99, 7.43, 4.33, 1.00, 0.00, -8.87, -13.03, -16.53, -19.60 };

            CollectionAssert.AreEqual(expected, ds.GetMassFunction(-5, 5));
        }

        [TestMethod]
        public void GetMassFunction_ReturnsZeroWhenDenominatorIsZero()
        {
            DataService ds = new DataService();

            CollectionAssert.AreEqual(new double[] { 0 }, ds.GetMassFunction(1, 1));
        }
    }
}
