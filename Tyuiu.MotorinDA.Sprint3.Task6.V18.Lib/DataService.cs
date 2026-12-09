using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.MotorinDA.Sprint3.Task6.V18.Lib
{
    public class DataService : ISprint3Task6V18
    {
        public int GetSumTheDivisors(int startValue, int stopValue)
        {
            int sum = 0;
            for (long number = startValue; number <= stopValue; number++)
            {
                for (int divisor = 1; divisor < 10; divisor++)
                {
                    if (number % divisor == 0)
                    {
                        sum += divisor;
                    }
                }
            }

            return sum;
        }
    }
}
