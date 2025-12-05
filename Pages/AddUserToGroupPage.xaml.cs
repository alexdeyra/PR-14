using EF_Core.Models;
using EF_Core.Models.Service;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace EF_Core.Pages
{
    public partial class AddUserToGroupPage : Page, INotifyPropertyChanged
    {
        private User _user;
        public InterestGroupService InterestGroupService { get; set; } = new();
        public UserInterestGroupService UserInterestGroupService { get; set; } = new();

        public string UserName => _user?.Login ?? "";

        private InterestGroup _selectedGroup;
        public InterestGroup SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged();
            }
        }

        private DateTime _joinedAt = DateTime.Today;
        public DateTime JoinedAt
        {
            get => _joinedAt;
            set
            {
                _joinedAt = value;
                OnPropertyChanged();
            }
        }

        private bool _isModerator;
        public bool IsModerator
        {
            get => _isModerator;
            set
            {
                _isModerator = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public AddUserToGroupPage(User user)
        {
            InitializeComponent();
            _user = user;
            DataContext = this;
            InterestGroupService.GetAll();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (JoinedAt > DateTime.Today)
            {
                MessageBox.Show("Дата вступления не может быть в будущем!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var userInterestGroup = new UserInterestGroup
            {
                UserId = _user.Id,
                User = _user,
                InterestGroupId = SelectedGroup.Id,
                InterestGroup = SelectedGroup,
                JoinedAt = JoinedAt,
                IsModerator = IsModerator
            };

            var result = UserInterestGroupService.AddUserToGroup(userInterestGroup);

            if (result != null)
            {
                // Добавляем в локальную коллекцию пользователя
                if (_user.UserInterestGroups == null)
                    _user.UserInterestGroups = new System.Collections.ObjectModel.ObservableCollection<UserInterestGroup>();

                _user.UserInterestGroups.Add(result);

                NavigationService.GoBack();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}