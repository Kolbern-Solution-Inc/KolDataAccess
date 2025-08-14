using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
 
    public class SiteTypeDeptPosition : INotifyPropertyChanged
    {
        private string id;
        private string siteTypeDeptID;
        private string siteTypeID;
        private string siteTypeCode;
        private string siteTypeName;
        private string deptCode;
        private string deptName;
        private string positionID;
        private string positionCode;
        private string positionName;
        private Guid deleteIndexer= Guid.Parse("00000000-0000-0000-0000-000000000000");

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

        public string SiteTypeDeptID
        {
            get { return siteTypeDeptID; }
            set
            {
                if (siteTypeDeptID != value)
                {
                    siteTypeDeptID = value;
                    OnPropertyChanged(nameof(SiteTypeDeptID));
                }
            }
        }

        public string SiteTypeID
        {
            get { return siteTypeID; }
            set
            {
                if (siteTypeID != value)
                {
                    siteTypeID = value;
                    OnPropertyChanged(nameof(SiteTypeID));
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

        public Guid DeleteIndexer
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
