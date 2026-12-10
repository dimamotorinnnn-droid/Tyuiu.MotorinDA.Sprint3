using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.MotorinDA.Sprint3.TaskReview.V11.Lib
{
    public class DataService : ISprint3Task7V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] values = new double[stopValue - startValue + 1];

            for (int i = 0; i < values.Length; i++)
            {
                int x = startValue + i;
                double denominator = 2 - 2.0 * x;
                if (denominator == 0)
                {
                    values[i] = 0;
                    continue;
                }

                double result = Math.Cos(x) + Math.Sin(x) / denominator - 4.0 * x;
                values[i] = Math.Round(result, 2);
            }

            return values;
        }
    }
}
