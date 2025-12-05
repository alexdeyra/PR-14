using EF_Core.Models.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace EF_Core.Models.Service
{
    public class InterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public ObservableCollection<InterestGroup> InterestGroups { get; set; } = new();

        public InterestGroupService()
        {
            GetAll();
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            try
            {
                var groups = _db.InterestGroups
                    .AsNoTracking() // Добавляем AsNoTracking
                    .ToList();

                InterestGroups.Clear();
                foreach (var group in groups)
                    InterestGroups.Add(group);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void GetAllWithUsers()
        {
            try
            {
                var groups = _db.InterestGroups
                    .AsNoTracking() // Добавляем AsNoTracking
                    .Include(g => g.UserInterestGroups)
                    .ThenInclude(uig => uig.User)
                    .ThenInclude(u => u.Profile)
                    .ToList();

                InterestGroups.Clear();
                foreach (var group in groups)
                    InterestGroups.Add(group);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп с пользователями: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ИСПРАВЛЕННЫЙ МЕТОД LoadRelations
        public void LoadRelations(InterestGroup group)
        {
            try
            {
                // Создаем новый контекст для безопасной загрузки связей
                using (var newContext = new AppDbContext())
                {
                    var freshGroup = newContext.InterestGroups
                        .Include(g => g.UserInterestGroups)
                        .ThenInclude(uig => uig.User)
                        .ThenInclude(u => u.Profile)
                        .FirstOrDefault(g => g.Id == group.Id);

                    if (freshGroup != null)
                    {
                        // Копируем связи в исходный объект
                        group.UserInterestGroups = freshGroup.UserInterestGroups;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки связей: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ИСПРАВЛЕННЫЙ МЕТОД RefreshGroup
        public void RefreshGroup(InterestGroup group)
        {
            try
            {
                using (var newContext = new AppDbContext())
                {
                    var freshGroup = newContext.InterestGroups
                        .Include(g => g.UserInterestGroups)
                        .ThenInclude(uig => uig.User)
                        .ThenInclude(u => u.Profile)
                        .FirstOrDefault(g => g.Id == group.Id);

                    if (freshGroup != null)
                    {
                        // Обновляем связи
                        group.UserInterestGroups = freshGroup.UserInterestGroups;

                        // Обновляем в ObservableCollection
                        var index = InterestGroups.IndexOf(group);
                        if (index >= 0)
                        {
                            // Создаем копию без отслеживания
                            var copy = new InterestGroup
                            {
                                Id = group.Id,
                                Title = group.Title,
                                Description = group.Description,
                                UserInterestGroups = group.UserInterestGroups
                            };

                            InterestGroups[index] = copy;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления группы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Остальные методы без изменений
        public void Add(InterestGroup group)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(group.Title))
                {
                    MessageBox.Show("Название группы не может быть пустым!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка уникальности названия
                if (_db.InterestGroups.Any(g => g.Title.ToLower() == group.Title.ToLower()))
                {
                    MessageBox.Show("Группа с таким названием уже существует!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newGroup = new InterestGroup
                {
                    Title = group.Title.Trim(),
                    Description = group.Description?.Trim() ?? ""
                };

                _db.InterestGroups.Add(newGroup);

                if (Commit() > 0)
                {
                    InterestGroups.Add(newGroup);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления группы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void Update(InterestGroup group)
        {
            try
            {
                var existingGroup = _db.InterestGroups.Find(group.Id);
                if (existingGroup != null)
                {
                    // Проверка уникальности (кроме текущей группы)
                    if (_db.InterestGroups.Any(g => g.Id != group.Id && g.Title.ToLower() == group.Title.ToLower()))
                    {
                        MessageBox.Show("Группа с таким названием уже существует!", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    existingGroup.Title = group.Title.Trim();
                    existingGroup.Description = group.Description?.Trim() ?? "";

                    Commit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления группы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void Remove(InterestGroup group)
        {
            try
            {
                var existingGroup = _db.InterestGroups.Find(group.Id);
                if (existingGroup != null)
                {
                    _db.InterestGroups.Remove(existingGroup);
                    if (Commit() > 0)
                    {
                        if (InterestGroups.Contains(group))
                            InterestGroups.Remove(group);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления группы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}