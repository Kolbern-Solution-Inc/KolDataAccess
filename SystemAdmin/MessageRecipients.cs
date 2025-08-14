using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    
    public class MessageRecipients : INotifyPropertyChanged
    {
        private string _id;
        private string _siteID;
        private string _siteCode;
        private string _siteName;
        private string _positionCode;
        private string _positionName;
        private string _userName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        [Key]
        [MaxLength(50)]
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

        [MaxLength(50)]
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

        [MaxLength(50)]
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

        [MaxLength(200)]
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

        [MaxLength(50)]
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

        [MaxLength(200)]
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

        [MaxLength(200)]
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged(nameof(UserName));
                }
            }
        }

        [MaxLength(50)]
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
