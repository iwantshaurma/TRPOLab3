using System;

namespace TRPOLab3.Lib
{
    public class Calc
    {
        /// <summary>
        /// Вычисляет площадь кругового сегмента.
        /// </summary>
        /// <param name="radius">Радиус окружности (должен быть > 0).</param>
        /// <param name="angleRadians">Центральный угол в радианах (должен быть > 0 и < 2*PI).</param>
        /// <returns>Площадь сегмента.</returns>
        public double SegmentArea(double radius, double angleRadians)
        {
            if (radius <= 0)
                throw new ArgumentException("Радиус должен быть положительным.", nameof(radius));
            if (angleRadians <= 0 || angleRadians >= 2 * Math.PI)
                throw new ArgumentException("Угол должен быть в диапазоне (0, 2π).", nameof(angleRadians));

            return 0.5 * radius * radius * (angleRadians - Math.Sin(angleRadians));
        }
    }
}