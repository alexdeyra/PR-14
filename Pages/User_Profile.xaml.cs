using EF_Core.Models;
using EF_Core.Models.Service;
using Microsoft.Win32;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.EntityFrameworkCore;
using EF_Core.Models.Context;
using System.Collections.ObjectModel;

namespace EF_Core.Pages
{
    public partial class User_Profile : Page
    {
        public UserService _service = new();
        public User _user;

        public User_Profile(User user)
        {
            InitializeComponent();
            _user = user;

            if (_user.Profile == null)
            {
                _user.Profile = new UserProfile
                {
                    UserId = _user.Id,
                    User = _user
                };
            }

            DataContext = _user.Profile;
            LoadUserGroups();
        }

        // ИСПРАВЛЕННЫЙ МЕТОД LoadUserGroups
        private void LoadUserGroups()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var userWithGroups = context.Users
                        .AsNoTracking() // Добавляем AsNoTracking
                        .Include(u => u.UserInterestGroups)
                        .ThenInclude(uig => uig.InterestGroup)
                        .FirstOrDefault(u => u.Id == _user.Id);

                    if (userWithGroups != null)
                    {
                        // Обновляем коллекцию пользователя
                        _user.UserInterestGroups = userWithGroups.UserInterestGroups;

                        // Создаем новую ObservableCollection для обновления UI
                        var observableCollection = new ObservableCollection<UserInterestGroup>(
                            _user.UserInterestGroups ?? new System.Collections.ObjectModel.ObservableCollection<UserInterestGroup>()
                        );

                        UserGroupsListView.ItemsSource = observableCollection;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // НОВЫЙ МЕТОД: Добавление группы в список
        public void AddGroupToUserList(UserInterestGroup userInterestGroup)
        {
            if (_user.UserInterestGroups == null)
                _user.UserInterestGroups = new System.Collections.ObjectModel.ObservableCollection<UserInterestGroup>();

            // Создаем копию без отслеживания
            var copy = new UserInterestGroup
            {
                UserId = userInterestGroup.UserId,
                InterestGroupId = userInterestGroup.InterestGroupId,
                JoinedAt = userInterestGroup.JoinedAt,
                IsModerator = userInterestGroup.IsModerator,
                User = new User
                {
                    Id = userInterestGroup.User.Id,
                    Login = userInterestGroup.User.Login,
                    Name = userInterestGroup.User.Name
                },
                InterestGroup = new InterestGroup
                {
                    Id = userInterestGroup.InterestGroup.Id,
                    Title = userInterestGroup.InterestGroup.Title
                }
            };

            _user.UserInterestGroups.Add(copy);

            // Обновляем ListView
            var observableCollection = new ObservableCollection<UserInterestGroup>(_user.UserInterestGroups);
            UserGroupsListView.ItemsSource = observableCollection;
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            _service.Commit();
            _service.GetAll();
            MessageBox.Show("Профиль сохранен!", "Успех",
                          MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.GoBack();
        }

        private void Go_back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Select_Avaterurl(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Все файлы (*.*)|*.*",
                Title = "Выберите аватар"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _user.Profile.Avaterlurl = openFileDialog.FileName;
                DataContext = null;
                DataContext = _user.Profile;
            }
        }

        private void AddToGroup_Click(object sender, RoutedEventArgs e)
        {
            var addPage = new AddUserToGroupPage(_user);
            NavigationService.Navigate(addPage);
        }
    }
}