using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   

    public class RoleReportAccessRight : INotifyPropertyChanged
    {
        private string id;
        private string roleReportID;
        private string accessRightID;
        private string roleCode;
        private string reportName;
        private string accessRightCode;
        private string accessRightName;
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

        public string RoleReportID
        {
            get { return roleReportID; }
            set
            {
                if (roleReportID != value)
                {
                    roleReportID = value;
                    OnPropertyChanged(nameof(RoleReportID));
                }
            }
        }

        public string AccessRightID
        {
            get { return accessRightID; }
            set
            {
                if (accessRightID != value)
                {
                    accessRightID = value;
                    OnPropertyChanged(nameof(AccessRightID));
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

        public string AccessRightCode
        {
            get { return accessRightCode; }
            set
            {
                if (accessRightCode != value)
                {
                    accessRightCode = value;
                    OnPropertyChanged(nameof(AccessRightCode));
                }
            }
        }

        public string AccessRightName
        {
            get { return accessRightName; }
            set
            {
                if (accessRightName != value)
                {
                    accessRightName = value;
                    OnPropertyChanged(nameof(AccessRightName));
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
