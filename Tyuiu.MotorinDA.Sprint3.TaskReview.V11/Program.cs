using System;
using Tyuiu.MotorinDA.Sprint3.TaskReview.V11.Lib;

namespace Tyuiu.MotorinDA.Sprint3.TaskReview.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #Review                                                         *");
            Console.WriteLine("* Вариант #11                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вывести таблицу значений F(x) = cos(x) + sin(x) / (2 - 2x) - 4x.        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const int startValue = -5;
            const int stopValue = 5;
            Console.WriteLine($"Отрезок [{startValue}, {stopValue}], шаг 1");

            double[] values = ds.GetMassFunction(startValue, stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"{"x",4} | {"F(x)",8}");
            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"{startValue + i,4} | {values[i],8:F2}");
            }
        }
    }
}
