using Tyuiu.KononenkoVA.Sprint2.Task5.V8.Lib;

namespace Tyuiu.KononenkoVA.Sprint2.Task5.V8
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Кононенко Владимир Андреевич | ИСПБ-25-1                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("Введите День:");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите Месяц:");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            string z = ds.FindDateOfPreviousDay(m,n);
            Console.WriteLine("Предыдущий день - " + z);

            Console.WriteLine("***************************************************************************");


        }
    }
}