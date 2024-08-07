using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class UserVisibleSite : INotifyPropertyChanged
    {
        private string visibleSiteID;
        private string visibleSiteCode;
        private string visibleSiteName;

        public string VisibleSiteID
        {
            get { return visibleSiteID; }
            set
            {
                if (visibleSiteID != value)
                {
                    visibleSiteID = value;
                    OnPropertyChanged(nameof(VisibleSiteID));
                }
            }
        }

        public string VisibleSiteCode
        {
            get { return visibleSiteCode; }
            set
            {
                if (visibleSiteCode != value)
                {
                    visibleSiteCode = value;
                    OnPropertyChanged(nameof(VisibleSiteCode));
                }
            }
        }

        public string VisibleSiteName
        {
            get { return visibleSiteName; }
            set
            {
                if (visibleSiteName != value)
                {
                    visibleSiteName = value;
                    OnPropertyChanged(nameof(VisibleSiteName));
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
