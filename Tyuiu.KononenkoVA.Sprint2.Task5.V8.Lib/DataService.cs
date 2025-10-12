using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KononenkoVA.Sprint2.Task5.V8.Lib
{
    public class DataService : ISprint2Task5V8
    {
        public string FindDateOfPreviousDay(int m, int n)
        {
            int day = n;
            int res;
            switch (m)
            {
                case 1:  
                case 3:  
                case 5:  
                case 7:  
                case 8:  
                case 10: 
                case 12: 
                    res = 31;
                    break;
                case 4:  
                case 6:  
                case 9:  
                case 11: 
                    res = 30;
                    break;
                case 2:  
                    res = 28;
                    break;
                default:
                    res = 0; 
                    break;

            }

            if (m == 1 && n == 1)
            {
                return "Ошибка: дата не может быть 1 января";
            }

            if (n > 1)
            {
                day -= 1;
            }
            else
            {
                res -= 1;
            }

                return day + "." + res;
        }
    }
}
