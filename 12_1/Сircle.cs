using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_1
{
    static class Circle
    {
        static public double GetLenght( double r)
        {
            return 2 * Math.PI * r;
        }
        static public double GetArea(double r)
        {
            return  Math.PI * r * r;
        }
        static public string matchPoint(double r, double x0, double y0, double x1, double y1)
        {
            if (Math.Pow((x1 - x0), 2) + Math.Pow((y1 - y0), 2) == r * r)
            { return "Заданная точка принадлежит окружности"; }
            else return "Заданная не точка принадлежит окружности";

        }
    }
}
