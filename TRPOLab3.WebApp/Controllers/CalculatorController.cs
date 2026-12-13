
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using TRPOLab3.Lib;
using TRPOLab3.WebApp.Models;

namespace TRPOLab3.WebApp.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly Calc _calc = new Calc();

        // GET: отображение страницы калькулятора
        [HttpGet]
        public IActionResult Index()
        {
            var model = new SegmentViewModel();

            return View(model);
        }

        // POST: получение данных и выполнение расчёта
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(SegmentViewModel model)
        {
            // Проверка заполнения полей
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Преобразование введённого радиуса
            if (!TryParseNumber(model.RadiusInput, out double radius))
            {
                ModelState.AddModelError(
                    nameof(model.RadiusInput),
                    "Радиус должен быть корректным числом."
                );

                return View(model);
            }

            // Преобразование введённого угла
            if (!TryParseNumber(model.AngleInput, out double angle))
            {
                ModelState.AddModelError(
                    nameof(model.AngleInput),
                    "Угол должен быть корректным числом."
                );

                return View(model);
            }

            // Проверка допустимого диапазона радиуса
            if (radius <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.RadiusInput),
                    "Радиус должен быть больше нуля."
                );

                return View(model);
            }

            // Проверка допустимого диапазона угла
            if (angle <= 0 || angle >= 2 * Math.PI)
            {
                ModelState.AddModelError(
                    nameof(model.AngleInput),
                    "Угол должен находиться в диапазоне от 0 до 2π радиан."
                );

                return View(model);
            }

            try
            {
                // Вызов метода математической библиотеки
                model.Result = _calc.SegmentArea(radius, angle);

                model.ErrorMessage = null;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                model.ErrorMessage = ex.Message;

                return View(model);
            }

            // Возвращение представления с результатом
            return View(model);
        }

        // Безопасное преобразование введённой строки в число
        private static bool TryParseNumber(
            string? input,
            out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string normalized = input.Trim().Replace(',', '.');

            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value
            ) &&
            !double.IsNaN(value) &&
            !double.IsInfinity(value);
        }
    }
}
