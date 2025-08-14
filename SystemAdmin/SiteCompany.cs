using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    

    public class SiteCompany : INotifyPropertyChanged
    {
        private string _id;
        private string _siteID;
        private string _companyID;
        private string _siteCode;
        private string _siteName;
        private string _companyCode;
        private string _companyName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string SiteID
        {
            get { return _siteID; }
            set { _siteID = value; OnPropertyChanged(nameof(SiteID)); }
        }

        public string CompanyID
        {
            get { return _companyID; }
            set { _companyID = value; OnPropertyChanged(nameof(CompanyID)); }
        }

        public string SiteCode
        {
            get { return _siteCode; }
            set { _siteCode = value; OnPropertyChanged(nameof(SiteCode)); }
        }

        public string SiteName
        {
            get { return _siteName; }
            set { _siteName = value; OnPropertyChanged(nameof(SiteName)); }
        }

        public string CompanyCode
        {
            get { return _companyCode; }
            set { _companyCode = value; OnPropertyChanged(nameof(CompanyCode)); }
        }

        public string CompanyName
        {
            get { return _companyName; }
            set { _companyName = value; OnPropertyChanged(nameof(CompanyName)); }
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
