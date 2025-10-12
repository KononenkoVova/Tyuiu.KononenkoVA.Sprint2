using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KononenkoVA.Sprint2.Task5.V8.Lib
{
    public class DataService : ISprint2Task5V8
    {
        public string FindDateOfPreviousDay(int m, int n)
        {
            int day, mon;
            switch (m)
            {
                case 1:  
                case 3:  
                case 5:  
                case 7:  
                case 8:  
                case 10: 
                case 12: 
                    day = 31;
                    break;
                case 4:  
                case 6:  
                case 9:  
                case 11: 
                    day = 30;
                    break;
                case 2:  
                    day = 28;
                    break;
                default:
                    day = 0; 
                    break;

            }

            if (m == 1 && n == 1)
            {
                return "Ошибка: дата не может быть 1 января";
            }

            if (n > 1)
            {
                day = n - 1;
                mon = m;
            }
            else
            {
                mon = m - 1;
            }

            string dayStr = day < 10 ? "0" + day : day.ToString();
            string monthStr = mon < 10 ? "0" + mon : mon.ToString();

            return dayStr + "." + monthStr;
        }
    }
}
