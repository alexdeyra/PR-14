using EF_Core.Models.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EF_Core.Rules.Validations
{
    public class Login : ValidationRule
    {
        public override ValidationResult Validate(object? value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Логин не может быть пустым");

            if (input.Length < 5)
                return new ValidationResult(false, "Логин должен содержать минимум 5 символов");

            if (input.Contains(" "))
                return new ValidationResult(false, "Логин не должен содержать пробелы");

            
            if (!string.IsNullOrEmpty(input) && !Unique_login(input))
                return new ValidationResult(false, "Такой логин уже существует");

            return ValidationResult.ValidResult;
        }

        private bool Unique_login(string login)
        {
            using (var context = new AppDbContext())
            {
                
                int loginCount = context.Users
                    .Count(u => u.Login.ToLower() == login.ToLower());

                return loginCount == 0;
            }
        }
    }
}