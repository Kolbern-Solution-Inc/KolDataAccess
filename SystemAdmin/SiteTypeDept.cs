using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class SiteTypeDept : INotifyPropertyChanged
    {
        private string _id;
        private string _siteTypeID;
        private string _siteTypeCode;
        private string _siteTypeName;
        private string _deptID;
        private string _deptCode;
        private string _deptName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        public string SiteTypeID
        {
            get { return _siteTypeID; }
            set
            {
                _siteTypeID = value;
                OnPropertyChanged(nameof(SiteTypeID));
            }
        }

        public string SiteTypeCode
        {
            get { return _siteTypeCode; }
            set
            {
                _siteTypeCode = value;
                OnPropertyChanged(nameof(SiteTypeCode));
            }
        }

        public string SiteTypeName
        {
            get { return _siteTypeName; }
            set
            {
                _siteTypeName = value;
                OnPropertyChanged(nameof(SiteTypeName));
            }
        }

        public string DeptID
        {
            get { return _deptID; }
            set
            {
                _deptID = value;
                OnPropertyChanged(nameof(DeptID));
            }
        }

        public string DeptCode
        {
            get { return _deptCode; }
            set
            {
                _deptCode = value;
                OnPropertyChanged(nameof(DeptCode));
            }
        }

        public string DeptName
        {
            get { return _deptName; }
            set
            {
                _deptName = value;
                OnPropertyChanged(nameof(DeptName));
            }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set
            {
                _deleteIndexer = value;
                OnPropertyChanged(nameof(DeleteIndexer));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
