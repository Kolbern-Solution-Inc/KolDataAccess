using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class SiteDeptPosition : INotifyPropertyChanged
    {
        private string _id;
        private string _siteDeptID;
        private string _positionID;
        private string _deptID;
        private string _siteSubTypeID;
        private string _siteID;
        private string _siteCode;
        private string _siteName;
        private string _siteSubTypeCode;
        private string _siteSubTypeName;
        private string _deptCode;
        private string _deptName;
        private string _positionCode;
        private string _positionName;
        private int _positionNo;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string SiteDeptID
        {
            get { return _siteDeptID; }
            set
            {
                if (_siteDeptID != value)
                {
                    _siteDeptID = value;
                    OnPropertyChanged(nameof(SiteDeptID));
                }
            }
        }

        public string PositionID
        {
            get { return _positionID; }
            set
            {
                if (_positionID != value)
                {
                    _positionID = value;
                    OnPropertyChanged(nameof(PositionID));
                }
            }
        }

        public string DeptID
        {
            get { return _deptID; }
            set
            {
                if (_deptID != value)
                {
                    _deptID = value;
                    OnPropertyChanged(nameof(DeptID));
                }
            }
        }

        public string SiteSubTypeID
        {
            get { return _siteSubTypeID; }
            set
            {
                if (_siteSubTypeID != value)
                {
                    _siteSubTypeID = value;
                    OnPropertyChanged(nameof(SiteSubTypeID));
                }
            }
        }

        public string SiteID
        {
            get { return _siteID; }
            set
            {
                if (_siteID != value)
                {
                    _siteID = value;
                    OnPropertyChanged(nameof(SiteID));
                }
            }
        }

        public string SiteCode
        {
            get { return _siteCode; }
            set
            {
                if (_siteCode != value)
                {
                    _siteCode = value;
                    OnPropertyChanged(nameof(SiteCode));
                }
            }
        }

        public string SiteName
        {
            get { return _siteName; }
            set
            {
                if (_siteName != value)
                {
                    _siteName = value;
                    OnPropertyChanged(nameof(SiteName));
                }
            }
        }

        public string SiteSubTypeCode
        {
            get { return _siteSubTypeCode; }
            set
            {
                if (_siteSubTypeCode != value)
                {
                    _siteSubTypeCode = value;
                    OnPropertyChanged(nameof(SiteSubTypeCode));
                }
            }
        }

        public string SiteSubTypeName
        {
            get { return _siteSubTypeName; }
            set
            {
                if (_siteSubTypeName != value)
                {
                    _siteSubTypeName = value;
                    OnPropertyChanged(nameof(SiteSubTypeName));
                }
            }
        }

        public string DeptCode
        {
            get { return _deptCode; }
            set
            {
                if (_deptCode != value)
                {
                    _deptCode = value;
                    OnPropertyChanged(nameof(DeptCode));
                }
            }
        }

        public string DeptName
        {
            get { return _deptName; }
            set
            {
                if (_deptName != value)
                {
                    _deptName = value;
                    OnPropertyChanged(nameof(DeptName));
                }
            }
        }

        public string PositionCode
        {
            get { return _positionCode; }
            set
            {
                if (_positionCode != value)
                {
                    _positionCode = value;
                    OnPropertyChanged(nameof(PositionCode));
                }
            }
        }

        public string PositionName
        {
            get { return _positionName; }
            set
            {
                if (_positionName != value)
                {
                    _positionName = value;
                    OnPropertyChanged(nameof(PositionName));
                }
            }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set
            {
                if (_positionNo != value)
                {
                    _positionNo = value;
                    OnPropertyChanged(nameof(PositionNo));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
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
