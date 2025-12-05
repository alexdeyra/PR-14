using EF_Core.Models.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EF_Core.Rules.Validations
{
    public class Email : ValidationRule
    {
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Email не может быть пустым");

            // Проверка формата email
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(input))
                return new ValidationResult(false, "Неверный формат email (пример: user@example.com)");

            // Проверка на уникальность
            if (!Unique_email(input))
                return new ValidationResult(false, "Такой email уже существует");

            return ValidationResult.ValidResult;
        }

        public bool Unique_email(string email)
        {
            using (var context = new AppDbContext())
            {
                int emailCount = context.Users
                    .Count(u => u.Email.ToLower() == email.ToLower());

                return emailCount == 0;
            }
        }
    }
}