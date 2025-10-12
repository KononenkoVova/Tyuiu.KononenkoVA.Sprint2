using Tyuiu.KononenkoVA.Sprint2.Task7.V15.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task6.V9
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #9                                                              *");
            Console.WriteLine("* Выполнил: Кононенко Владимир Андреевич | ИСПБ-25-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("Введите X:");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите Y:");
            double y = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            bool z = ds.CheckDotInShadedArea(x, y);
            if (z == true)
            {
                Console.WriteLine("Да, точка находится в заштрихованной области");
            }
            else
            {
                Console.WriteLine("Нет, точка не находится в области");
            }

            Console.WriteLine("***************************************************************************");


        }
    }
}