using EF_Core.Models.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace EF_Core.Models.Service
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            GetAll();
        }

        public int Commit()
        {
            try
            {
                return _db.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
            }
        }

        public void Add(User user)
        {
            try
            {
               
                var newUser = new User
                {
                    Name = user.Name?.Trim() ?? "",
                    Login = user.Login?.Trim() ?? "",
                    Email = user.Email?.Trim() ?? "",
                    Password = user.Password?.Trim() ?? "",
                    CreatedAt = user.CreatedAt,
                    RoleId = user.Role?.Id ?? user.RoleId
                };

               
                if (user.Profile != null)
                {
                    newUser.Profile = new UserProfile
                    {
                        Phone = user.Profile.Phone?.Trim() ?? "",
                        BIO = user.Profile.BIO?.Trim() ?? "",
                        BirthDay = user.Profile.BirthDay,
                        Avaterlurl = user.Profile.Avaterlurl
                    };
                }

                _db.Users.Add(newUser);

              
                if (Commit() > 0)
                {
                    
                    _db.Entry(newUser).Reference(u => u.Role).Load();
                    _db.Entry(newUser).Reference(u => u.Profile).Load();

                    
                    Users.Add(newUser);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // В методе GetAll() добавьте загрузку групп:
        public void GetAll()
        {
            try
            {
                var users = _db.Users
                    .AsNoTracking() // Добавляем AsNoTracking
                    .Include(s => s.Profile)
                    .Include(s => s.Role)
                    .Include(s => s.UserInterestGroups)
                    .ThenInclude(uig => uig.InterestGroup)
                    .ToList();

                Users.Clear();
                foreach (var user in users)
                {
                    Users.Add(user);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Добавьте этот метод в UserService:
        public void RefreshUser(User user)
        {
            try
            {
                // Отсоединяем и загружаем заново
                _db.Entry(user).State = EntityState.Detached;

                var freshUser = _db.Users
                    .Include(u => u.Profile)
                    .Include(u => u.Role)
                    .Include(u => u.UserInterestGroups)
                    .ThenInclude(uig => uig.InterestGroup)
                    .FirstOrDefault(u => u.Id == user.Id);

                if (freshUser != null)
                {
                    // Обновляем коллекцию
                    var index = Users.IndexOf(user);
                    if (index >= 0)
                    {
                        Users[index] = freshUser;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления пользователя: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
