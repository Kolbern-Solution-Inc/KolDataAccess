using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  

    public class RoleAvailableForSiteDeptPosition : INotifyPropertyChanged
    {
        private string _id;
        private string _siteSubTypeID;
        private string _deptID;
        private string _positionID;
        private string _roleID;
        private string _code;
        private string _name;
        private string _deptCode;
        private string _deptName;
        private string _positionCode;
        private string _positionName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string SiteSubTypeID
        {
            get { return _siteSubTypeID; }
            set { _siteSubTypeID = value; OnPropertyChanged(nameof(SiteSubTypeID)); }
        }

        public string DeptID
        {
            get { return _deptID; }
            set { _deptID = value; OnPropertyChanged(nameof(DeptID)); }
        }

        public string PositionID
        {
            get { return _positionID; }
            set { _positionID = value; OnPropertyChanged(nameof(PositionID)); }
        }

        public string RoleID
        {
            get { return _roleID; }
            set { _roleID = value; OnPropertyChanged(nameof(RoleID)); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string DeptCode
        {
            get { return _deptCode; }
            set { _deptCode = value; OnPropertyChanged(nameof(DeptCode)); }
        }

        public string DeptName
        {
            get { return _deptName; }
            set { _deptName = value; OnPropertyChanged(nameof(DeptName)); }
        }

        public string PositionCode
        {
            get { return _positionCode; }
            set { _positionCode = value; OnPropertyChanged(nameof(PositionCode)); }
        }

        public string PositionName
        {
            get { return _positionName; }
            set { _positionName = value; OnPropertyChanged(nameof(PositionName)); }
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
