using EF_Core.Models.Protocols;
using System;

namespace EF_Core.Models
{
    public class UserProfile : ObservableObject
    {
        #region Private
        int _id;
        string _avatarlurl;
        string _phone;
        DateTime _birthday;
        string _bio;
        int _userId;
        User _user;
        string defaultAvatarPath = System.IO.Path.Combine(AppContext.BaseDirectory, @"images\plug.jpg");
        #endregion

        public int Id { get => _id; set { _id = value; SetProperty(ref _id, value); } }

        public string Avaterlurl { get => _avatarlurl ?? defaultAvatarPath; set { _avatarlurl = string.IsNullOrEmpty(value) ? defaultAvatarPath : value; SetProperty(ref _avatarlurl, value); } }

        public string Phone
        {
            get => _phone ?? "";
            set { _phone = value ?? ""; SetProperty(ref _phone, value); }
        }

        public DateTime BirthDay
        {
            get => _birthday;
            set
            {
                if (value > DateTime.Today)
                    value = DateTime.Today;
                _birthday = value == default(DateTime) ? DateTime.Today : value;
                SetProperty(ref _birthday, value);
            }
        }

        public string BIO
        {
            get => _bio ?? "";
            set { _bio = value ?? ""; SetProperty(ref _bio, value); }
        }

        public User User { get => _user; set { _user = value; SetProperty(ref _user, value); } }

        public int UserId { get => _userId; set { _userId = value; SetProperty(ref _userId, value); } }
    }
}