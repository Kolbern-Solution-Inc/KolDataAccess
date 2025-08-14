using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   

    public class RoleReport : INotifyPropertyChanged
    {
        private string id;
        private string roleID;
        private string reportID;
        private string roleCode;
        private string roleName;
        private string reportName;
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

        public string ReportID
        {
            get { return reportID; }
            set
            {
                if (reportID != value)
                {
                    reportID = value;
                    OnPropertyChanged(nameof(ReportID));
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

        public string ReportName
        {
            get { return reportName; }
            set
            {
                if (reportName != value)
                {
                    reportName = value;
                    OnPropertyChanged(nameof(ReportName));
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
