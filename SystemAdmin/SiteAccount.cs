using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{


    public class SiteAccount : INotifyPropertyChanged
    {
        private string _id;
        private string _siteID;
        private string _accountID;
        private string _siteCode;
        private string _siteName;
        private string _accountCode;
        private string _accountName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public string AccountID
        {
            get => _accountID;
            set
            {
                if (_accountID != value)
                {
                    _accountID = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public string AccountCode
        {
            get => _accountCode;
            set
            {
                if (_accountCode != value)
                {
                    _accountCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AccountName
        {
            get => _accountName;
            set
            {
                if (_accountName != value)
                {
                    _accountName = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }
    }

}
