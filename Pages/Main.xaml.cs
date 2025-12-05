using EF_Core.Models;
using EF_Core.Models.Service;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace EF_Core.Pages
{
    public partial class Main : Page, INotifyPropertyChanged
    {
        private UserService _userService = new();
        public UserService UserService
        {
            get => _userService;
            set
            {
                _userService = value;
                OnPropertyChanged();
            }
        }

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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public Main()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            UserService.GetAll();
        }

        private void Add_user(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Add_User(null, UserService));
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя из списка!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            NavigationService.Navigate(new Add_User(SelectedUser, UserService));
        }

        private void EditProfile(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя из списка!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedUser.Profile == null)
            {
                SelectedUser.Profile = new UserProfile();
            }

            NavigationService.Navigate(new User_Profile(SelectedUser));
        }

        private void ViewRoleUsers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleUsers());
        }

        // НОВЫЙ МЕТОД: Переход к группам интересов
        private void ViewInterestGroups_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroups());
        }
    }
}