using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EF_Core.Rules.Validations
{
    public class TextRules : ValidationRule
    {
        public int MinLength { get; set; } = 1;
        public int MaxLength { get; set; } = 100;
        public bool AllowDigits { get; set; } = false;
        public bool AllowSpaces { get; set; } = true;

        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            var input = value?.ToString()?.Trim() ?? "";

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Поле не может быть пустым");

            if (input.Length < MinLength)
                return new ValidationResult(false, $"Минимальная длина: {MinLength} символов");

            if (input.Length > MaxLength)
                return new ValidationResult(false, $"Максимальная длина: {MaxLength} символов");

            if (!AllowDigits && input.Any(char.IsDigit))
                return new ValidationResult(false, "Не должно содержать цифры");

            if (!AllowSpaces && input.Contains(" "))
                return new ValidationResult(false, "Не должно содержать пробелы");

            return ValidationResult.ValidResult;
        }
    }
}