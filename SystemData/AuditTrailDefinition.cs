using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;



namespace KolbernMLA.KolDataAccess.SystemData
{
        public class AuditTrailDefinition : INotifyPropertyChanged
        {
            private string _id;
            private string _objectTypeID;
            private string _objectTypeCode;
            private string _objectTypeName;
            private string _columnName;
            private bool _isActive;
            private bool _forInsert;
            private bool _forUpdate;
            private bool _forDelete;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set { _id = value; NotifyPropertyChanged(); }
            }

            public string ObjectTypeID
            {
                get { return _objectTypeID; }
                set { _objectTypeID = value; NotifyPropertyChanged(); }
            }

            public string ObjectTypeCode
            {
                get { return _objectTypeCode; }
                set { _objectTypeCode = value; NotifyPropertyChanged(); }
            }

            public string ObjectTypeName
            {
                get { return _objectTypeName; }
                set { _objectTypeName = value; NotifyPropertyChanged(); }
            }

            public string ColumnName
            {
                get { return _columnName; }
                set { _columnName = value; NotifyPropertyChanged(); }
            }

            public bool IsActive
            {
                get { return _isActive; }
                set { _isActive = value; NotifyPropertyChanged(); }
            }

            public bool ForInsert
            {
                get { return _forInsert; }
                set { _forInsert = value; NotifyPropertyChanged(); }
            }

            public bool ForUpdate
            {
                get { return _forUpdate; }
                set { _forUpdate = value; NotifyPropertyChanged(); }
            }

            public bool ForDelete
            {
                get { return _forDelete; }
                set { _forDelete = value; NotifyPropertyChanged(); }
            }

            public string DeleteIndexer
            {
                get { return _deleteIndexer; }
                set { _deleteIndexer = value; NotifyPropertyChanged(); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
