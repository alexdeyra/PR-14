using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EF_Core.Rules.Validations
{
    public class PhoneValidation : ValidationRule
    {
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            
            if (string.IsNullOrEmpty(input))
                return ValidationResult.ValidResult;

            
            string digitsOnly = new string(input.Where(c => char.IsDigit(c)).ToArray());

            
            if (digitsOnly.Length != 11)
                return new ValidationResult(false, "Номер телефона должен содержать 11 цифр");

            
            if (!digitsOnly.StartsWith("7") && !digitsOnly.StartsWith("8"))
                return new ValidationResult(false, "Номер должен начинаться с 7 или 8");

            return ValidationResult.ValidResult;
        }
    }
}