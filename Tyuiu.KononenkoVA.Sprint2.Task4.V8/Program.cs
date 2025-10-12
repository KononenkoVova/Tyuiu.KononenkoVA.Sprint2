using Tyuiu.KononenkoVA.Sprint2.Task4.V8.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task3.V27
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Кононенко Владимир Андреевич | ИСПБ-25-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("Введите X:");
            double x = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите Y:");
            double y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            double z = ds.Calculate(x,y);
            Console.WriteLine("Значение функции = " + z);

            Console.WriteLine("***************************************************************************");


        }
    }
}