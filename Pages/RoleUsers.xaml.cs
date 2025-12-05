using EF_Core.Models;
using EF_Core.Models.Service;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace EF_Core.Pages
{
    public partial class RoleUsers : Page, INotifyPropertyChanged
    {
        public RoleService RoleService { get; set; } = new();
        public UserService UserService { get; set; } = new();

        private Role _selectedRole;
        public Role SelectedRole
        {
            get => _selectedRole;
            set
            {
                _selectedRole = value;
                OnPropertyChanged();
                LoadUsersByRole();
                OnPropertyChanged(nameof(UsersCountText));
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

        private ObservableCollection<User> _roleUsersList = new();
        public ObservableCollection<User> RoleUsersList
        {
            get => _roleUsersList;
            set
            {
                _roleUsersList = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(UsersCountText));
            }
        }

        public string UsersCountText
        {
            get
            {
                if (SelectedRole == null)
                    return "Выберите роль для просмотра пользователей";

                return $"Пользователей с ролью '{SelectedRole.Title}': {RoleUsersList.Count}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public RoleUsers()
        {
            InitializeComponent();
            DataContext = this;

           
            RoleService.GetAll();
            UserService.GetAll();
        }

        private void LoadUsersByRole()
        {
            if (SelectedRole == null)
            {
                RoleUsersList.Clear();
                return;
            }

            var users = UserService.Users
                .Where(u => u.RoleId == SelectedRole.Id)
                .ToList();

            RoleUsersList = new ObservableCollection<User>(users);
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new Add_User(SelectedUser, UserService));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}