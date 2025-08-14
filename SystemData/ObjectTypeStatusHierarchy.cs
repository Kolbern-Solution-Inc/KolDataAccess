using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemData
{
        public class ObjectTypeStatusHierarchy : INotifyPropertyChanged
        {
            private string _id;
            private string _objectTypeStatusID;
            private string _objectTypeID;
            private string _statusID;
            private string _objectTypeCode;
            private string _statusCode;
            private string _statusName;
            private string _childObjectTypeStatusID;
            private string _childObjectTypeID;
            private string _childStatusID;
            private string _childObjectTypeCode;
            private string _childStatusCode;
            private string _childStatusName;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            public string ID
            {
                get { return _id; }
                set
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }

            public string ObjectTypeStatusID
            {
                get { return _objectTypeStatusID; }
                set
                {
                    _objectTypeStatusID = value;
                    OnPropertyChanged(nameof(ObjectTypeStatusID));
                }
            }

            public string ObjectTypeID
            {
                get { return _objectTypeID; }
                set
                {
                    _objectTypeID = value;
                    OnPropertyChanged(nameof(ObjectTypeID));
                }
            }

            public string StatusID
            {
                get { return _statusID; }
                set
                {
                    _statusID = value;
                    OnPropertyChanged(nameof(StatusID));
                }
            }

            public string ObjectTypeCode
            {
                get { return _objectTypeCode; }
                set
                {
                    _objectTypeCode = value;
                    OnPropertyChanged(nameof(ObjectTypeCode));
                }
            }

            public string StatusCode
            {
                get { return _statusCode; }
                set
                {
                    _statusCode = value;
                    OnPropertyChanged(nameof(StatusCode));
                }
            }

            public string StatusName
            {
                get { return _statusName; }
                set
                {
                    _statusName = value;
                    OnPropertyChanged(nameof(StatusName));
                }
            }

            public string ChildObjectTypeStatusID
            {
                get { return _childObjectTypeStatusID; }
                set
                {
                    _childObjectTypeStatusID = value;
                    OnPropertyChanged(nameof(ChildObjectTypeStatusID));
                }
            }

            public string ChildObjectTypeID
            {
                get { return _childObjectTypeID; }
                set
                {
                    _childObjectTypeID = value;
                    OnPropertyChanged(nameof(ChildObjectTypeID));
                }
            }

            public string ChildStatusID
            {
                get { return _childStatusID; }
                set
                {
                    _childStatusID = value;
                    OnPropertyChanged(nameof(ChildStatusID));
                }
            }

            public string ChildObjectTypeCode
            {
                get { return _childObjectTypeCode; }
                set
                {
                    _childObjectTypeCode = value;
                    OnPropertyChanged(nameof(ChildObjectTypeCode));
                }
            }

            public string ChildStatusCode
            {
                get { return _childStatusCode; }
                set
                {
                    _childStatusCode = value;
                    OnPropertyChanged(nameof(ChildStatusCode));
                }
            }

            public string ChildStatusName
            {
                get { return _childStatusName; }
                set
                {
                    _childStatusName = value;
                    OnPropertyChanged(nameof(ChildStatusName));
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

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

