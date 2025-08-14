using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   

    public class PositionHierarchy : INotifyPropertyChanged
    {
        private string _id;
        private string _siteDeptPositionSuffixID;
        private string _siteID;
        private string _siteCode;
        private string _siteName;
        private string _positionCode;
        private string _positionName;
        private string _suffixCode;
        private bool _isPrefix;
        private bool _isActive;
        private string _parentSiteDeptPositionSuffixID;
        private string _parentSiteID;
        private string _parentSiteCode;
        private string _parentSiteName;
        private string _parentPositionCode;
        private string _parentPositionName;
        private string _parentSuffixCode;
        private bool _parentIsPrefix;
        private bool _parentIsActive;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string SiteDeptPositionSuffixID
        {
            get => _siteDeptPositionSuffixID;
            set
            {
                if (_siteDeptPositionSuffixID != value)
                {
                    _siteDeptPositionSuffixID = value;
                    OnPropertyChanged(nameof(SiteDeptPositionSuffixID));
                }
            }
        }

        public string SiteID
        {
            get => _siteID;
            set
            {
                if (_siteID != value)
                {
                    _siteID = value;
                    OnPropertyChanged(nameof(SiteID));
                }
            }
        }

        public string SiteCode
        {
            get => _siteCode;
            set
            {
                if (_siteCode != value)
                {
                    _siteCode = value;
                    OnPropertyChanged(nameof(SiteCode));
                }
            }
        }

        public string SiteName
        {
            get => _siteName;
            set
            {
                if (_siteName != value)
                {
                    _siteName = value;
                    OnPropertyChanged(nameof(SiteName));
                }
            }
        }

        public string PositionCode
        {
            get => _positionCode;
            set
            {
                if (_positionCode != value)
                {
                    _positionCode = value;
                    OnPropertyChanged(nameof(PositionCode));
                }
            }
        }

        public string PositionName
        {
            get => _positionName;
            set
            {
                if (_positionName != value)
                {
                    _positionName = value;
                    OnPropertyChanged(nameof(PositionName));
                }
            }
        }

        public string SuffixCode
        {
            get => _suffixCode;
            set
            {
                if (_suffixCode != value)
                {
                    _suffixCode = value;
                    OnPropertyChanged(nameof(SuffixCode));
                }
            }
        }

        public bool IsPrefix
        {
            get => _isPrefix;
            set
            {
                if (_isPrefix != value)
                {
                    _isPrefix = value;
                    OnPropertyChanged(nameof(IsPrefix));
                }
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    OnPropertyChanged(nameof(IsActive));
                }
            }
        }

        public string ParentSiteDeptPositionSuffixID
        {
            get => _parentSiteDeptPositionSuffixID;
            set
            {
                if (_parentSiteDeptPositionSuffixID != value)
                {
                    _parentSiteDeptPositionSuffixID = value;
                    OnPropertyChanged(nameof(ParentSiteDeptPositionSuffixID));
                }
            }
        }

        public string ParentSiteID
        {
            get => _parentSiteID;
            set
            {
                if (_parentSiteID != value)
                {
                    _parentSiteID = value;
                    OnPropertyChanged(nameof(ParentSiteID));
                }
            }
        }

        public string ParentSiteCode
        {
            get => _parentSiteCode;
            set
            {
                if (_parentSiteCode != value)
                {
                    _parentSiteCode = value;
                    OnPropertyChanged(nameof(ParentSiteCode));
                }
            }
        }

        public string ParentSiteName
        {
            get => _parentSiteName;
            set
            {
                if (_parentSiteName != value)
                {
                    _parentSiteName = value;
                    OnPropertyChanged(nameof(ParentSiteName));
                }
            }
        }

        public string ParentPositionCode
        {
            get => _parentPositionCode;
            set
            {
                if (_parentPositionCode != value)
                {
                    _parentPositionCode = value;
                    OnPropertyChanged(nameof(ParentPositionCode));
                }
            }
        }

        public string ParentPositionName
        {
            get => _parentPositionName;
            set
            {
                if (_parentPositionName != value)
                {
                    _parentPositionName = value;
                    OnPropertyChanged(nameof(ParentPositionName));
                }
            }
        }

        public string ParentSuffixCode
        {
            get => _parentSuffixCode;
            set
            {
                if (_parentSuffixCode != value)
                {
                    _parentSuffixCode = value;
                    OnPropertyChanged(nameof(ParentSuffixCode));
                }
            }
        }

        public bool ParentIsPrefix
        {
            get => _parentIsPrefix;
            set
            {
                if (_parentIsPrefix != value)
                {
                    _parentIsPrefix = value;
                    OnPropertyChanged(nameof(ParentIsPrefix));
                }
            }
        }

        public bool ParentIsActive
        {
            get => _parentIsActive;
            set
            {
                if (_parentIsActive != value)
                {
                    _parentIsActive = value;
                    OnPropertyChanged(nameof(ParentIsActive));
                }
            }
        }

        public string DeleteIndexer
        {
            get => _deleteIndexer;
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
