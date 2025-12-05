using EF_Core.Models;
using EF_Core.Models.Service;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel; 

namespace EF_Core.Pages
{
    public partial class InterestGroups : Page, INotifyPropertyChanged
    {
        public InterestGroupService InterestGroupService { get; set; } = new();
        public UserService UserService { get; set; } = new();

        private InterestGroup _selectedGroup;
        public InterestGroup SelectedGroup
        {
            get => _selectedGroup;
            set
            {
                _selectedGroup = value;
                OnPropertyChanged();
                LoadCurrentGroup();
                LoadGroupMembers();
            }
        }

        private InterestGroup _currentGroup = new();
        public InterestGroup CurrentGroup
        {
            get => _currentGroup;
            set
            {
                _currentGroup = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public InterestGroups()
        {
            InitializeComponent();
            DataContext = this;
            InterestGroupService.GetAllWithUsers();
            UserService.GetAll();
        }

        private void LoadCurrentGroup()
        {
            if (SelectedGroup != null)
            {
                CurrentGroup = new InterestGroup
                {
                    Id = SelectedGroup.Id,
                    Title = SelectedGroup.Title,
                    Description = SelectedGroup.Description
                };
            }
            else
            {
                CurrentGroup = new InterestGroup();
            }
        }

        private void LoadGroupMembers()
        {
            if (SelectedGroup != null)
            {
                InterestGroupService.LoadRelations(SelectedGroup);
                GroupMembersListView.ItemsSource = SelectedGroup.UserInterestGroups;
            }
            else
            {
                GroupMembersListView.ItemsSource = null;
            }
        }

        
        public void RefreshGroupMembers()
        {
            if (SelectedGroup != null)
            {
               
                LoadGroupMembers();

                
                OnPropertyChanged(nameof(SelectedGroup));
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            TitleError.Text = "";

            if (string.IsNullOrWhiteSpace(CurrentGroup.Title))
            {
                TitleError.Text = "Название группы обязательно";
                return;
            }

            if (CurrentGroup.Id == 0)
            {
                InterestGroupService.Add(CurrentGroup);
                CurrentGroup = new InterestGroup();
            }
            else
            {
                InterestGroupService.Update(CurrentGroup);
                InterestGroupService.GetAllWithUsers();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null) return;

            if (MessageBox.Show($"Удалить группу '{SelectedGroup.Title}'?", "Подтверждение",
                               MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                InterestGroupService.Remove(SelectedGroup);
                CurrentGroup = new InterestGroup();
            }
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGroup == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new AddUserToGroup(SelectedGroup));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}