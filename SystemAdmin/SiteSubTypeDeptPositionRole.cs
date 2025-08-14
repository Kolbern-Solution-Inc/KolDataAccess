using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class SiteSubTypeDeptPositionRole : INotifyPropertyChanged
    {
        private string id;
        private string siteSubTypeDeptPositionID;
        private string siteSubTypeID;
        private string siteSubTypeCode;
        private string siteSubTypeName;
        private string deptID;
        private string deptCode;
        private string deptName;
        private string positionID;
        private string positionCode;
        private string positionName;
        private string roleID;
        private string roleCode;
        private string roleName;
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

        public string SiteSubTypeDeptPositionID
        {
            get { return siteSubTypeDeptPositionID; }
            set
            {
                if (siteSubTypeDeptPositionID != value)
                {
                    siteSubTypeDeptPositionID = value;
                    OnPropertyChanged(nameof(SiteSubTypeDeptPositionID));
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

        public string RoleID
        {
            get { return roleID; }
            set
            {
                if (roleID != value)
                {
                    roleID = value;
                    OnPropertyChanged(nameof(RoleID));
                }
            }
        }

        public string RoleCode
        {
            get { return roleCode; }
            set
            {
                if (roleCode != value)
                {
                    roleCode = value;
                    OnPropertyChanged(nameof(RoleCode));
                }
            }
        }

        public string RoleName
        {
            get { return roleName; }
            set
            {
                if (roleName != value)
                {
                    roleName = value;
                    OnPropertyChanged(nameof(RoleName));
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

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

}
