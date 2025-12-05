using EF_Core.Models.Protocols;
using System.Collections.ObjectModel;

namespace EF_Core.Models
{
    public class InterestGroup : ObservableObject
    {
        private int _id;
        private string _title;
        private string _description;
        private ObservableCollection<UserInterestGroup> _userInterestGroups;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Title
        {
            get => _title ?? string.Empty;
            set => SetProperty(ref _title, value);
        }

        public string Description
        {
            get => _description ?? string.Empty;
            set => SetProperty(ref _description, value);
        }

        public ObservableCollection<UserInterestGroup> UserInterestGroups
        {
            get => _userInterestGroups;
            set => SetProperty(ref _userInterestGroups, value);
        }

        public InterestGroup()
        {
            UserInterestGroups = new ObservableCollection<UserInterestGroup>();
        }

        public override string ToString()
        {
            return Title;
        }
    }
}