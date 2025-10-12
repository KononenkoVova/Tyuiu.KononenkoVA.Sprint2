using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.KononenkoVA.Sprint2.Task7.V15.Lib
{
    public class DataService : ISprint2Task7V15
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            bool xRange = (x >= -2 && x <= 1) || (x >= 1 && x <= 2);

            bool yRange = y >= 1 && y <= 2;

            bool flag = xRange && yRange;
            return flag;
        }
    }
}
