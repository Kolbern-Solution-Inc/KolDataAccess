using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class LinkSite : INotifyPropertyChanged
    {
        private string _id;
        private string _linkID;
        private string _linkName;
        private string _siteID;
        private string _siteCode;
        private string _siteName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string LinkID
        {
            get { return _linkID; }
            set { _linkID = value; OnPropertyChanged(nameof(LinkID)); }
        }

        public string LinkName
        {
            get { return _linkName; }
            set { _linkName = value; OnPropertyChanged(nameof(LinkName)); }
        }

        public string SiteID
        {
            get { return _siteID; }
            set { _siteID = value; OnPropertyChanged(nameof(SiteID)); }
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
