using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  
    public class DepartmentAvailableForSite : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string siteSubTypeID;
        private string siteSubTypeCode;
        private string siteSubTypeName;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get { return code; }
            set
            {
                if (code != value)
                {
                    code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string SiteSubTypeID
        {
            get { return siteSubTypeID; }
            set
            {
                if (siteSubTypeID != value)
                {
                    siteSubTypeID = value;
                    OnPropertyChanged(nameof(SiteSubTypeID));
                }
            }
        }

        public string SiteSubTypeCode
        {
            get { return siteSubTypeCode; }
            set
            {
                if (siteSubTypeCode != value)
                {
                    siteSubTypeCode = value;
                    OnPropertyChanged(nameof(SiteSubTypeCode));
                }
            }
        }

        public string SiteSubTypeName
        {
            get { return siteSubTypeName; }
            set
            {
                if (siteSubTypeName != value)
                {
                    siteSubTypeName = value;
                    OnPropertyChanged(nameof(SiteSubTypeName));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
            set
            {
                if (deleteIndexer != value)
                {
                    deleteIndexer = value;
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
