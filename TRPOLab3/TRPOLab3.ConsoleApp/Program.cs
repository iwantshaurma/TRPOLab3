using System;
using TRPOLab3.Lib;

namespace TRPOLab3.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Вычисление площади кругового сегмента");
            Console.WriteLine("--------------------------------------");

            Console.Write("Введите радиус окружности: ");
            if (!double.TryParse(Console.ReadLine(), out double radius))
            {
                Console.WriteLine("Ошибка: радиус должен быть числом.");
                return;
            }

            Console.Write("Введите центральный угол в радианах: ");
            if (!double.TryParse(Console.ReadLine(), out double angle))
            {
                Console.WriteLine("Ошибка: угол должен быть числом.");
                return;
            }

            try
            {
                var calc = new Calc();
                double area = calc.SegmentArea(radius, angle);
                Console.WriteLine($"Площадь сегмента: {area:F4}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}