using EF_Core.Models.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace EF_Core.Models.Service
{
    public class UserInterestGroupService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;

        public UserInterestGroup AddUserToGroup(UserInterestGroup userInterestGroup)
        {
            try
            {
                
                bool alreadyExists = _db.UserInterestGroups
                    .Any(uig => uig.UserId == userInterestGroup.UserId &&
                               uig.InterestGroupId == userInterestGroup.InterestGroupId);

                if (alreadyExists)
                {
                    MessageBox.Show("Пользователь уже состоит в этой группе!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return null;
                }

                // Устанавливаем дату вступления
                if (userInterestGroup.JoinedAt == default)
                    userInterestGroup.JoinedAt = DateTime.Today;

                var newMembership = new UserInterestGroup
                {
                    UserId = userInterestGroup.UserId,
                    InterestGroupId = userInterestGroup.InterestGroupId,
                    JoinedAt = userInterestGroup.JoinedAt,
                    IsModerator = userInterestGroup.IsModerator
                };

                _db.UserInterestGroups.Add(newMembership);
                _db.SaveChanges();

                
                _db.Entry(newMembership).Reference(uig => uig.User).Load();
                _db.Entry(newMembership).Reference(uig => uig.InterestGroup).Load();
                _db.Entry(newMembership.User).Reference(u => u.Profile).Load();

                MessageBox.Show("Пользователь успешно добавлен в группу!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);

                return newMembership;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пользователя в группу: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        public void RemoveUserFromGroup(int userId, int groupId)
        {
            try
            {
                var membership = _db.UserInterestGroups
                    .FirstOrDefault(uig => uig.UserId == userId && uig.InterestGroupId == groupId);

                if (membership != null)
                {
                    _db.UserInterestGroups.Remove(membership);
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления пользователя из группы: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void UpdateMembership(UserInterestGroup userInterestGroup)
        {
            try
            {
                var membership = _db.UserInterestGroups
                    .FirstOrDefault(uig => uig.UserId == userInterestGroup.UserId &&
                                         uig.InterestGroupId == userInterestGroup.InterestGroupId);

                if (membership != null)
                {
                    membership.JoinedAt = userInterestGroup.JoinedAt;
                    membership.IsModerator = userInterestGroup.IsModerator;
                    _db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления членства: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool IsUserInGroup(int userId, int groupId)
        {
            return _db.UserInterestGroups
                .Any(uig => uig.UserId == userId && uig.InterestGroupId == groupId);
        }
    }
}