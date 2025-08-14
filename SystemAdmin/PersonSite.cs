using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class PersonSite : INotifyPropertyChanged
    {
        private string _id;
        private string _personId;
        private string _siteId;
        private string _lastName;
        private string _siteCode;
        private string? _siteName;
        private bool _isSelected;
        private bool _isActive;
        private bool? _isSpotVessel;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string PersonID
        {
            get { return _personId; }
            set { _personId = value; OnPropertyChanged(nameof(PersonID)); }
        }

        public string SiteID
        {
            get { return _siteId; }
            set { _siteId = value; OnPropertyChanged(nameof(SiteID)); }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string SiteCode
        {
            get { return _siteCode; }
            set { _siteCode = value; OnPropertyChanged(nameof(SiteCode)); }
        }

        public string? SiteName
        {
            get { return _siteName; }
            set { _siteName = value; OnPropertyChanged(nameof(SiteName)); }
        }

        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
        }

        public bool? IsSpotVessel
        {
            get { return _isSpotVessel; }
            set { _isSpotVessel = value; OnPropertyChanged(nameof(IsSpotVessel)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
