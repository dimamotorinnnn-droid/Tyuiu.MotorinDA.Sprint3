using Tyuiu.MotorinDA.Sprint3.Task5.V27.Lib;

namespace Tyuiu.MotorinDA.Sprint3.Task5.V27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Моторин Д.А. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Вложенные циклы                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #27                                                             *");
            Console.WriteLine("* Выполнил: Моторин Дмитрий Алексеевич | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            const int x = 2;
            const int startI = 1;
            const int startK = 1;
            const int stopI = 3;
            const int stopK = 10;
            Console.WriteLine($"x = {x}, i от {startI} до {stopI}, k от {startK} до {stopK}");

            double result = ds.GetSumSumSeries(x, startI, startK, stopI, stopK);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"y = {result:F3}");
        }
    }
}
