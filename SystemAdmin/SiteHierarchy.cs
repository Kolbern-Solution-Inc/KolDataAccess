using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   
        public class SiteHierarchy : INotifyPropertyChanged
        {
            private string _id;
            private string? _code;
            private string _name;
            private string? _identifierID;
            private string? _identifierName;
            private string? _iconCode;
            private string? _parentID;
            private string? _rootID;
            private int? _branchNo;
            private int? _positionNo;
            private string? _foreignID;
            private string? _foreignCode;
            private string? _foreignName;
            private string? _selfID;
            private string? _field3;
            private string? _field4;
            private string? _idField;
            private string? _objectTypeID;
            private string? _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            public string ID
            {
                get => _id;
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? Code
            {
                get => _code;
                set
                {
                    if (_code != value)
                    {
                        _code = value;
                        OnPropertyChanged();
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
                        OnPropertyChanged();
                    }
                }
            }

            public string? IdentifierID
            {
                get => _identifierID;
                set
                {
                    if (_identifierID != value)
                    {
                        _identifierID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? IdentifierName
            {
                get => _identifierName;
                set
                {
                    if (_identifierName != value)
                    {
                        _identifierName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? IconCode
            {
                get => _iconCode;
                set
                {
                    if (_iconCode != value)
                    {
                        _iconCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? ParentID
            {
                get => _parentID;
                set
                {
                    if (_parentID != value)
                    {
                        _parentID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? RootID
            {
                get => _rootID;
                set
                {
                    if (_rootID != value)
                    {
                        _rootID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public int? BranchNo
            {
                get => _branchNo;
                set
                {
                    if (_branchNo != value)
                    {
                        _branchNo = value;
                        OnPropertyChanged();
                    }
                }
            }

            public int? PositionNo
            {
                get => _positionNo;
                set
                {
                    if (_positionNo != value)
                    {
                        _positionNo = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? ForeignID
            {
                get => _foreignID;
                set
                {
                    if (_foreignID != value)
                    {
                        _foreignID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? ForeignCode
            {
                get => _foreignCode;
                set
                {
                    if (_foreignCode != value)
                    {
                        _foreignCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? ForeignName
            {
                get => _foreignName;
                set
                {
                    if (_foreignName != value)
                    {
                        _foreignName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? SelfID
            {
                get => _selfID;
                set
                {
                    if (_selfID != value)
                    {
                        _selfID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? Field3
            {
                get => _field3;
                set
                {
                    if (_field3 != value)
                    {
                        _field3 = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? Field4
            {
                get => _field4;
                set
                {
                    if (_field4 != value)
                    {
                        _field4 = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? IDField
            {
                get => _idField;
                set
                {
                    if (_idField != value)
                    {
                        _idField = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? ObjectTypeID
            {
                get => _objectTypeID;
                set
                {
                    if (_objectTypeID != value)
                    {
                        _objectTypeID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string? Description
            {
                get => _description;
                set
                {
                    if (_description != value)
                    {
                        _description = value;
                        OnPropertyChanged();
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
                        OnPropertyChanged();
                    }
                }
            }
        }


}
