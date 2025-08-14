using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    

    public class PositionAvailableForSiteDept : INotifyPropertyChanged
    {
        private string id;
        private string siteSubTypeID;
        private string deptID;
        private string code;
        private string name;
        private string siteSubTypeCode;
        private string siteSubTypeName;
        private string deptCode;
        private string deptName;
        private int noOfPositions;
        private int? positionNo;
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

        public int NoOfPositions
        {
            get { return noOfPositions; }
            set
            {
                if (noOfPositions != value)
                {
                    noOfPositions = value;
                    OnPropertyChanged(nameof(NoOfPositions));
                }
            }
        }

        public int? PositionNo
        {
            get { return positionNo; }
            set
            {
                if (positionNo != value)
                {
                    positionNo = value;
                    OnPropertyChanged(nameof(PositionNo));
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
