using EF_Core.Models.Protocols;
using System;

namespace EF_Core.Models
{
    public class UserInterestGroup : ObservableObject
    {
        private int _userId;
        private User _user;
        private int _interestGroupId;
        private InterestGroup _interestGroup;
        private DateTime _joinedAt;
        private bool _isModerator;

        public int UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        public int InterestGroupId
        {
            get => _interestGroupId;
            set => SetProperty(ref _interestGroupId, value);
        }

        public InterestGroup InterestGroup
        {
            get => _interestGroup;
            set => SetProperty(ref _interestGroup, value);
        }

        public DateTime JoinedAt
        {
            get => _joinedAt;
            set => SetProperty(ref _joinedAt, value);
        }

        public bool IsModerator
        {
            get => _isModerator;
            set => SetProperty(ref _isModerator, value);
        }

        public UserInterestGroup()
        {
            JoinedAt = DateTime.Today;
        }
    }
}