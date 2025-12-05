using EF_Core.Models;
using EF_Core.Models.Service;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace EF_Core.Pages
{
    public partial class Add_User : Page
    {
        public UserService _userService;
        public User _user = new();
        bool isEdit = false;

        public Add_User(User? editUser = null, UserService? userService = null)
        {
            InitializeComponent();

            _userService = userService ?? new UserService();

            if (editUser != null)
            {
                _user = editUser;
                isEdit = true;
                Sidebar.Visibility = Visibility.Visible;
            }
            else
            {
                Sidebar.Visibility = Visibility.Hidden;
            }

            if (!isEdit)
            {
                _user.CreatedAt = DateTime.Today;
                _user.Profile = new UserProfile
                {
                    Phone = "",
                    BIO = "",
                    BirthDay = DateTime.Today
                };
            }
            else
            {
                if (_user.Profile == null)
                {
                    _user.Profile = new UserProfile();
                }
                _user.Profile.Phone ??= "";
                _user.Profile.BIO ??= "";
            }

            var roleService = new RoleService();
            RoleComboBox.ItemsSource = roleService.Roles;
            RoleComboBox.DisplayMemberPath = "Title";
            RoleComboBox.SelectedItem = _user.Role;

            DataContext = _user;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            
            ClearErrors();

            
            bool isValid = true;

            
            if (string.IsNullOrWhiteSpace(_user.Login))
            {
                LoginError.Text = "Логин не может быть пустым";
                isValid = false;
            }
            else if (_user.Login.Length < 5)
            {
                LoginError.Text = "Логин должен содержать минимум 5 символов";
                isValid = false;
            }
            else if (_user.Login.Contains(" "))
            {
                LoginError.Text = "Логин не должен содержать пробелы";
                isValid = false;
            }

           
            if (string.IsNullOrWhiteSpace(_user.Name))
            {
                NameError.Text = "Имя не может быть пустым";
                isValid = false;
            }
            else if (_user.Name.Length < 2)
            {
                NameError.Text = "Имя должно содержать минимум 2 символа";
                isValid = false;
            }
            else if (_user.Name.Any(char.IsDigit))
            {
                NameError.Text = "Имя не должно содержать цифры";
                isValid = false;
            }

            
            if (string.IsNullOrWhiteSpace(_user.Email))
            {
                EmailError.Text = "Email не может быть пустым";
                isValid = false;
            }
            else
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!emailRegex.IsMatch(_user.Email))
                {
                    EmailError.Text = "Неверный формат email (пример: user@example.com)";
                    isValid = false;
                }
            }

            
            if (string.IsNullOrWhiteSpace(_user.Password))
            {
                PasswordError.Text = "Пароль не может быть пустым";
                isValid = false;
            }
            else if (_user.Password.Length < 8)
            {
                PasswordError.Text = "Длина пароля должна быть не менее 8 символов";
                isValid = false;
            }
            else
            {
                char[] specSymbols = new[] { '_', '!', '#', '$', '%', ')', '(', '&', '*', '-', '+', '=', '@' };

                if (!_user.Password.Any(c => specSymbols.Contains(c)))
                {
                    PasswordError.Text = "Пароль должен содержать хотя бы один специальный символ";
                    isValid = false;
                }
                else if (!_user.Password.Any(char.IsUpper))
                {
                    PasswordError.Text = "Пароль должен содержать хотя бы одну заглавную букву";
                    isValid = false;
                }
                else if (!_user.Password.Any(char.IsLower))
                {
                    PasswordError.Text = "Пароль должен содержать хотя бы одну строчную букву";
                    isValid = false;
                }
                else if (!_user.Password.Any(char.IsDigit))
                {
                    PasswordError.Text = "Пароль должен содержать хотя бы одну цифру";
                    isValid = false;
                }
            }

           
            if (_user.CreatedAt < DateTime.Today)
            {
                DateError.Text = "Дата не может быть раньше сегодняшнего дня";
                isValid = false;
            }

            
            if (_user.Role == null)
            {
                RoleError.Text = "Выберите роль";
                isValid = false;
            }

            if (!isValid)
            {
                MessageBox.Show("Исправьте ошибки в форме перед сохранением!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (isEdit)
                {
                    _userService.Commit();
                    MessageBox.Show("Данные пользователя обновлены!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _userService.Add(_user);
                    MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearErrors()
        {
            LoginError.Text = "";
            NameError.Text = "";
            EmailError.Text = "";
            PasswordError.Text = "";
            DateError.Text = "";
            RoleError.Text = "";
        }

        private void Back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void View_Profile(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new User_Profile(_user));
        }
    }
}