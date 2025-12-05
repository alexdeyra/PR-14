using EF_Core.Models;
using EF_Core.Models.Service;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace EF_Core.Pages
{
    public partial class AddUserToGroup : Page, INotifyPropertyChanged
    {
        private InterestGroup _group;
        public UserService UserService { get; set; } = new();
        public UserInterestGroupService UserInterestGroupService { get; set; } = new();

        public string GroupTitle => _group?.Title ?? "";

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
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

        public AddUserToGroup(InterestGroup group)
        {
            InitializeComponent();
            _group = group;
            DataContext = this;
            UserService.GetAll();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя!", "Ошибка",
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
                UserId = SelectedUser.Id,
                User = SelectedUser,
                InterestGroupId = _group.Id,
                InterestGroup = _group,
                JoinedAt = JoinedAt,
                IsModerator = IsModerator
            };

            var result = UserInterestGroupService.AddUserToGroup(userInterestGroup);

            if (result != null)
            {
               
                if (NavigationService.Content is InterestGroups interestGroupsPage)
                {
                    interestGroupsPage.RefreshGroupMembers();
                    NavigationService.GoBack();
                }

                NavigationService.GoBack();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}