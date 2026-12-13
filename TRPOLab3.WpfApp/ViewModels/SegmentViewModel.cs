using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using TRPOLab3.Lib;

namespace TRPOLab3.WpfApp.ViewModels
{
    public class SegmentViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly Calc _calc = new Calc();
        private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        private string _radiusInput = "2";
        private string _angleInput = "1,5708";
        private string _resultText = "—";
        private string _formulaText = "S = (R² / 2) · (α − sin α)";
        private string _constraintsText = "R > 0;  0 < α < 2π (в радианах)";
        private string _imagePath = "pack://application:,,,/Assets/circle_segment.png";

        public SegmentViewModel()
        {
            ValidateAndCalculate();
        }

        public string RadiusInput
        {
            get => _radiusInput;
            set
            {
                if (_radiusInput != value)
                {
                    _radiusInput = value;
                    OnPropertyChanged();
                    ValidateAndCalculate();
                }
            }
        }

        public string AngleInput
        {
            get => _angleInput;
            set
            {
                if (_angleInput != value)
                {
                    _angleInput = value;
                    OnPropertyChanged();
                    ValidateAndCalculate();
                }
            }
        }

        public string ResultText
        {
            get => _resultText;
            private set
            {
                if (_resultText != value)
                {
                    _resultText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FormulaText
        {
            get => _formulaText;
            private set
            {
                if (_formulaText != value)
                {
                    _formulaText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ConstraintsText
        {
            get => _constraintsText;
            private set
            {
                if (_constraintsText != value)
                {
                    _constraintsText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImagePath
        {
            get => _imagePath;
            private set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        private void ValidateAndCalculate()
        {
            bool radiusParsed = TryParseNumber(RadiusInput, nameof(RadiusInput), "Радиус R", out double radius);
            bool angleParsed = TryParseNumber(AngleInput, nameof(AngleInput), "Угол α", out double angle);

            if (!radiusParsed || !angleParsed)
            {
                ResultText = "Некорректный ввод";
                return;
            }

            try
            {
                double area = _calc.SegmentArea(radius, angle);

                // Если до этого висела ошибка диапазона из SegmentArea, очищаем её
                ClearErrors(nameof(RadiusInput));
                ClearErrors(nameof(AngleInput));

                ResultText = $"{area:F4}";
            }
            catch (ArgumentException ex)
            {
                if (ex.ParamName == nameof(radius))
                {
                    SetError(nameof(RadiusInput), ex.Message);
                }
                else if (ex.ParamName == "angleRadians")
                {
                    SetError(nameof(AngleInput), ex.Message);
                }

                ResultText = "Вне допустимого диапазона";
            }
        }

        private bool TryParseNumber(string rawInput, string propertyName, string fieldName, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(rawInput))
            {
                SetError(propertyName, $"{fieldName}: введите значение.");
                return false;
            }

            string normalized = rawInput.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                double.IsNaN(value) || double.IsInfinity(value))
            {
                SetError(propertyName, $"{fieldName}: должно быть корректным числом.");
                return false;
            }

            ClearErrors(propertyName);
            return true;
        }

        private void SetError(string propertyName, string message)
        {
            _errors[propertyName] = new List<string> { message };
            OnErrorsChanged(propertyName);
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.Remove(propertyName))
            {
                OnErrorsChanged(propertyName);
            }
        }

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                return _errors.Values.SelectMany(e => e);
            }

            return _errors.TryGetValue(propertyName, out var list)
                ? list
                : Enumerable.Empty<string>();
        }

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}