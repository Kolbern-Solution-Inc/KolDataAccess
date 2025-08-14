using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{


    public class SiteDept : INotifyPropertyChanged
    {
        private string id;
        private string siteID;
        private string deptID;
        private string siteCode;
        private string siteName;
        private string deptCode;
        private string deptName;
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

        public string SiteID
        {
            get { return siteID; }
            set
            {
                if (siteID != value)
                {
                    siteID = value;
                    OnPropertyChanged(nameof(SiteID));
                }
            }
        }

        public string DeptID
        {
            get { return deptID; }
            set
            {
                if (deptID != value)
                {
                    deptID = value;
                    OnPropertyChanged(nameof(DeptID));
                }
            }
        }

        public string SiteCode
        {
            get { return siteCode; }
            set
            {
                if (siteCode != value)
                {
                    siteCode = value;
                    OnPropertyChanged(nameof(SiteCode));
                }
            }
        }

        public string SiteName
        {
            get { return siteName; }
            set
            {
                if (siteName != value)
                {
                    siteName = value;
                    OnPropertyChanged(nameof(SiteName));
                }
            }
        }

        public string DeptCode
        {
            get { return deptCode; }
            set
            {
                if (deptCode != value)
                {
                    deptCode = value;
                    OnPropertyChanged(nameof(DeptCode));
                }
            }
        }

        public string DeptName
        {
            get { return deptName; }
            set
            {
                if (deptName != value)
                {
                    deptName = value;
                    OnPropertyChanged(nameof(DeptName));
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

        private void OnPropertyChanged(string v)
        {
            throw new NotImplementedException();
        }

        public event PropertyChangedEventHandler PropertyChanged;

       

    }
}