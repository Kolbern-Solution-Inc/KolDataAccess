using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class User : INotifyPropertyChanged
    {
        private string? firstName;
        private string? middleName;
        private string lastName;
        private string? employeeNumber;
        private string? siteDeptPositionSuffixID;
        private string? siteID;
        private string? siteCode;
        private string? siteName;
        private string? deptID;
        private string? deptCode;
        private string? deptName;
        private string? positionID;
        private string? positionCode;
        private string? positionName;

        public event PropertyChangedEventHandler PropertyChanged;

        public string? FirstName
        {
            get { return firstName; }
            set
            {
                if (firstName != value)
                {
                    firstName = value;
                    OnPropertyChanged(nameof(FirstName));
                }
            }
        }

        public string? MiddleName
        {
            get { return middleName; }
            set
            {
                if (middleName != value)
                {
                    middleName = value;
                    OnPropertyChanged(nameof(MiddleName));
                }
            }
        }

        public string LastName
        {
            get { return lastName; }
            set
            {
                if (lastName != value)
                {
                    lastName = value;
                    OnPropertyChanged(nameof(LastName));
                }
            }
        }

        public string? EmployeeNumber
        {
            get { return employeeNumber; }
            set
            {
                if (employeeNumber != value)
                {
                    employeeNumber = value;
                    OnPropertyChanged(nameof(EmployeeNumber));
                }
            }
        }

        public string? SiteDeptPositionSuffixID
        {
            get { return siteDeptPositionSuffixID; }
            set
            {
                if (siteDeptPositionSuffixID != value)
                {
                    siteDeptPositionSuffixID = value;
                    OnPropertyChanged(nameof(SiteDeptPositionSuffixID));
                }
            }
        }

        public string? SiteID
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

        public string? SiteCode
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

        public string? SiteName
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

        public string? DeptID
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

        public string? DeptCode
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

        public string? DeptName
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

        public string? PositionID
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

        public string? PositionCode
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

        public string? PositionName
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

      

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
