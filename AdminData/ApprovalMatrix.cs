
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class ApprovalMatrix : INotifyPropertyChanged
        {
            private string _id;
            private string _moduleID;
            private string _name;
            private string _moduleName;
            private string _objectTypeID;
            private string _objectTypeCode;
            private string _objectTypeName;
            private int _escalationDays = 2; // Default value from schema
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000"; // Default value from schema

            public string ID
            {
                get { return _id; }
                set { _id = value; OnPropertyChanged(nameof(ID)); }
            }

            public string ModuleID
            {
                get { return _moduleID; }
                set { _moduleID = value; OnPropertyChanged(nameof(ModuleID)); }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; OnPropertyChanged(nameof(Name)); }
            }

            public string ModuleName
            {
                get { return _moduleName; }
                set { _moduleName = value; OnPropertyChanged(nameof(ModuleName)); }
            }

            public string ObjectTypeID
            {
                get { return _objectTypeID; }
                set { _objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
            }

            public string ObjectTypeCode
            {
                get { return _objectTypeCode; }
                set { _objectTypeCode = value; OnPropertyChanged(nameof(ObjectTypeCode)); }
            }

            public string ObjectTypeName
            {
                get { return _objectTypeName; }
                set { _objectTypeName = value; OnPropertyChanged(nameof(ObjectTypeName)); }
            }

            public int EscalationDays
            {
                get { return _escalationDays; }
                set { _escalationDays = value; OnPropertyChanged(nameof(EscalationDays)); }
            }

            public string Description
            {
                get { return _description; }
                set { _description = value; OnPropertyChanged(nameof(Description)); }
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

