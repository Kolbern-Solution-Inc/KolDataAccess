using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class SiteSubTypeDeptPosition : INotifyPropertyChanged
    {
        private string id;
        private string siteSubTypeID;
        private string siteSubTypeCode;
        private string siteSubTypeName;
        private string siteTypeDeptPositionID;
        private string siteTypeCode;
        private string siteTypeName;
        private string deptID;
        private string deptCode;
        private string deptName;
        private string positionID;
        private string positionCode;
        private string positionName;
        private int noOfPositions;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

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

        public string SiteTypeDeptPositionID
        {
            get { return siteTypeDeptPositionID; }
            set
            {
                if (siteTypeDeptPositionID != value)
                {
                    siteTypeDeptPositionID = value;
                    OnPropertyChanged(nameof(SiteTypeDeptPositionID));
                }
            }
        }

        public string SiteTypeCode
        {
            get { return siteTypeCode; }
            set
            {
                if (siteTypeCode != value)
                {
                    siteTypeCode = value;
                    OnPropertyChanged(nameof(SiteTypeCode));
                }
            }
        }

        public string SiteTypeName
        {
            get { return siteTypeName; }
            set
            {
                if (siteTypeName != value)
                {
                    siteTypeName = value;
                    OnPropertyChanged(nameof(SiteTypeName));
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

        public string PositionID
        {
            get { return positionID; }
            set
            {
                if (positionID != value)
                {
                    positionID = value;
                    OnPropertyChanged(nameof(PositionID));
                }
            }
        }

        public string PositionCode
        {
            get { return positionCode; }
            set
            {
                if (positionCode != value)
                {
                    positionCode = value;
                    OnPropertyChanged(nameof(PositionCode));
                }
            }
        }

        public string PositionName
        {
            get { return positionName; }
            set
            {
                if (positionName != value)
                {
                    positionName = value;
                    OnPropertyChanged(nameof(PositionName));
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

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
