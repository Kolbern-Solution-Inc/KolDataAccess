using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.DocManager
{


        public class TVTable : INotifyPropertyChanged
        {
            private string _uid;
            private string _id;
            private string _code;
            private string _name;
            private string _field3;
            private string _field4;
            private string _field5;
            private string _idField;
            private string _foreignID;
            private string _foreignCode;
            private string _foreignName;
            private string _selfID;
            private string _parentUID;
            private string _parentID;
            private string _rootUID;
            private string _rootID;
            private int _branchNo;
            private int _positionNo;
            private string _identifierID;
            private string _identifierName;
            private string _iconCode;
            private int _nodeType;
            private string _objectTypeID;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string UID
            {
                get => _uid;
                set
                {
                    if (_uid != value)
                    {
                        _uid = value;
                        OnPropertyChanged(nameof(UID));
                    }
                }
            }

            public string ID
            {
                get => _id;
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        OnPropertyChanged(nameof(ID));
                    }
                }
            }

            public string Code
            {
                get => _code;
                set
                {
                    if (_code != value)
                    {
                        _code = value;
                        OnPropertyChanged(nameof(Code));
                    }
                }
            }

            public string Name
            {
                get => _name;
                set
                {
                    if (_name != value)
                    {
                        _name = value;
                        OnPropertyChanged(nameof(Name));
                    }
                }
            }

            public string Field3
            {
                get => _field3;
                set
                {
                    if (_field3 != value)
                    {
                        _field3 = value;
                        OnPropertyChanged(nameof(Field3));
                    }
                }
            }

            public string Field4
            {
                get => _field4;
                set
                {
                    if (_field4 != value)
                    {
                        _field4 = value;
                        OnPropertyChanged(nameof(Field4));
                    }
                }
            }

            public string Field5
            {
                get => _field5;
                set
                {
                    if (_field5 != value)
                    {
                        _field5 = value;
                        OnPropertyChanged(nameof(Field5));
                    }
                }
            }

            public string IDField
            {
                get => _idField;
                set
                {
                    if (_idField != value)
                    {
                        _idField = value;
                        OnPropertyChanged(nameof(IDField));
                    }
                }
            }

            public string ForeignID
            {
                get => _foreignID;
                set
                {
                    if (_foreignID != value)
                    {
                        _foreignID = value;
                        OnPropertyChanged(nameof(ForeignID));
                    }
                }
            }

            public string ForeignCode
            {
                get => _foreignCode;
                set
                {
                    if (_foreignCode != value)
                    {
                        _foreignCode = value;
                        OnPropertyChanged(nameof(ForeignCode));
                    }
                }
            }

            public string ForeignName
            {
                get => _foreignName;
                set
                {
                    if (_foreignName != value)
                    {
                        _foreignName = value;
                        OnPropertyChanged(nameof(ForeignName));
                    }
                }
            }

            public string SelfID
            {
                get => _selfID;
                set
                {
                    if (_selfID != value)
                    {
                        _selfID = value;
                        OnPropertyChanged(nameof(SelfID));
                    }
                }
            }

            public string ParentUID
            {
                get => _parentUID;
                set
                {
                    if (_parentUID != value)
                    {
                        _parentUID = value;
                        OnPropertyChanged(nameof(ParentUID));
                    }
                }
            }

            public string ParentID
            {
                get => _parentID;
                set
                {
                    if (_parentID != value)
                    {
                        _parentID = value;
                        OnPropertyChanged(nameof(ParentID));
                    }
                }
            }

            public string RootUID
            {
                get => _rootUID;
                set
                {
                    if (_rootUID != value)
                    {
                        _rootUID = value;
                        OnPropertyChanged(nameof(RootUID));
                    }
                }
            }

            public string RootID
            {
                get => _rootID;
                set
                {
                    if (_rootID != value)
                    {
                        _rootID = value;
                        OnPropertyChanged(nameof(RootID));
                    }
                }
            }

            public int BranchNo
            {
                get => _branchNo;
                set
                {
                    if (_branchNo != value)
                    {
                        _branchNo = value;
                        OnPropertyChanged(nameof(BranchNo));
                    }
                }
            }

            public int PositionNo
            {
                get => _positionNo;
                set
                {
                    if (_positionNo != value)
                    {
                        _positionNo = value;
                        OnPropertyChanged(nameof(PositionNo));
                    }
                }
            }

            public string IdentifierID
            {
                get => _identifierID;
                set
                {
                    if (_identifierID != value)
                    {
                        _identifierID = value;
                        OnPropertyChanged(nameof(IdentifierID));
                    }
                }
            }

            public string IdentifierName
            {
                get => _identifierName;
                set
                {
                    if (_identifierName != value)
                    {
                        _identifierName = value;
                        OnPropertyChanged(nameof(IdentifierName));
                    }
                }
            }

            public string IconCode
            {
                get => _iconCode;
                set
                {
                    if (_iconCode != value)
                    {
                        _iconCode = value;
                        OnPropertyChanged(nameof(IconCode));
                    }
                }
            }

            public int NodeType
            {
                get => _nodeType;
                set
                {
                    if (_nodeType != value)
                    {
                        _nodeType = value;
                        OnPropertyChanged(nameof(NodeType));
                    }
                }
            }

            public string ObjectTypeID
            {
                get => _objectTypeID;
                set
                {
                    if (_objectTypeID != value)
                    {
                        _objectTypeID = value;
                        OnPropertyChanged(nameof(ObjectTypeID));
                    }
                }
            }

            public string Description
            {
                get => _description;
                set
                {
                    if (_description != value)
                    {
                        _description = value;
                        OnPropertyChanged(nameof(Description));
                    }
                }
            }

            public string DeleteIndexer
            {
                get => _deleteIndexer;
                set
                {
                    if (_deleteIndexer != value)
                    {
                        _deleteIndexer = value;
                        OnPropertyChanged(nameof(DeleteIndexer));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
  

