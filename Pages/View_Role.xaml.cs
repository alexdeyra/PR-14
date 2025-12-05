using EF_Core.Models;
using EF_Core.Models.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EF_Core.Pages
{
    
    public partial class View_Role : Page
    {
        public RoleService _service = new();
        public Role role = new ();

        private Role _newRole;
        public Role? NewRole { get; set; } = new ();


        public Role? test { get; set; } = null;

        private bool isEdit = false;

        public View_Role()
        {
            InitializeComponent();
            DataContext = this;
            Add_role_place.DataContext = NewRole;
        }

        private void Go_back(object sender,RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Add_Role(object sebnder,RoutedEventArgs e)
        {
            _service.Add(NewRole);
            _service.GetAll();
        }

        private void View_Users_List(object sender,RoutedEventArgs e)
        {

        }

    }
}
