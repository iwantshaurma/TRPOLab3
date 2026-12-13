
using System.ComponentModel.DataAnnotations;

namespace TRPOLab3.WebApp.Models
{
    public class SegmentViewModel
    {
        [Required(ErrorMessage = "Введите радиус окружности.")]
        [Display(Name = "Радиус окружности R")]
        public string RadiusInput { get; set; } = "2";

        [Required(ErrorMessage = "Введите центральный угол.")]
        [Display(Name = "Центральный угол α (в радианах)")]
        public string AngleInput { get; set; } = "1.5708";

        public double? Result { get; set; }

        public string? ErrorMessage { get; set; }
    }
}
