using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using EF_Core.Models.Protocols;

namespace EF_Core.Models
{
    public class User : ObservableObject
    {
        #region Private Fields
        private int id;
        private string? login;
        private string? name;
        private string? email;
        private string? password;
        private DateTime createdat = DateTime.Today;
        private UserProfile _profile;
        private int _roleid;
        private Role _role;
        private ObservableCollection<UserInterestGroup> _userInterestGroups;
        #endregion

        #region Properties

        public int Id
        {
            get => id;
            set
            {
                id = value;
                SetProperty(ref id, value);
            }
        }

        public string Login
        {
            get => login ?? string.Empty;
            set
            {
                login = string.IsNullOrEmpty(value) ? string.Empty : value;
                SetProperty(ref login, value);
            }
        }

        public string Name
        {
            get => name ?? string.Empty;
            set
            {
                name = string.IsNullOrEmpty(value) ? string.Empty : value;
                SetProperty(ref name, value);
            }
        }

        public string Email
        {
            get => email ?? string.Empty;
            set
            {
                email = value ?? string.Empty;
                SetProperty(ref email, value);
            }
        }

        public string Password
        {
            get => password ?? string.Empty;
            set
            {
                password = value ?? string.Empty;
                SetProperty(ref password, value);
            }
        }

        public DateTime CreatedAt
        {
            get => createdat;
            set
            {
                createdat = value;
                SetProperty(ref createdat, value);
            }
        }

        public UserProfile Profile
        {
            get => _profile;
            set
            {
                _profile = value;
                SetProperty(ref _profile, value);
            }
        }

        public int RoleId
        {
            get => _roleid;
            set
            {
                _roleid = value;
                SetProperty(ref _roleid, value);
            }
        }

        public Role Role
        {
            get => _role;
            set
            {
                _role = value;
                SetProperty(ref _role, value);
            }
        }

        public ObservableCollection<UserInterestGroup> UserInterestGroups
        {
            get => _userInterestGroups;
            set => SetProperty(ref _userInterestGroups, value);
        }

        #endregion

        #region Constructors

        public User()
        {
            login = string.Empty;
            name = string.Empty;
            email = string.Empty;
            password = string.Empty;
            createdat = DateTime.Today;
            UserInterestGroups = new ObservableCollection<UserInterestGroup>();
        }

        #endregion

        #region Overrides

        public override string ToString()
        {
            return $"{Login} ({Name})";
        }

        #endregion
    }
}