using EF_Core.Models.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EF_Core.Rules.Validations
{
    public class Password : ValidationRule
    {
        private char[] spec_simbols = new[] { '_', '!', '#', '$', '%', ')', '(', '&', '*', '-', '+', '=', '@' };

        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Пароль не может быть пустым");

            if (input.Length < 8)
                return new ValidationResult(false, "Длина пароля должна быть не менее 8 символов");

            if (!input.Any(c => spec_simbols.Contains(c)))
                return new ValidationResult(false, "Пароль должен содержать хотя бы один специальный символ: _ ! # $ % ) ( & * - + = @");

            if (!input.Any(char.IsUpper))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну заглавную букву");

            if (!input.Any(char.IsLower))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну строчную букву");

            if (!input.Any(char.IsDigit))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну цифру");

            return ValidationResult.ValidResult;
        }
    }
}