using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите радиус окружности");
            double r = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координаты центра окружности");
            double x0 = Convert.ToDouble(Console.ReadLine());
            double y0 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите координаты точки");
            double x1 = Convert.ToDouble(Console.ReadLine());
            double y1 = Convert.ToDouble(Console.ReadLine());
            double l = Circle.GetLenght(r);
            Console.WriteLine($"Длинна окружности {l}");
            double s = Circle.GetArea(r);
            Console.WriteLine($"Площадь круга {s}");
            Console.WriteLine(Circle.matchPoint(r, x0, y0, x1, y1));
            Console.ReadKey();

        }
    }
}
