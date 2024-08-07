using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.DocManager
{
  

    public class TVTableSimple : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _field3;
        private string _field4;
        private string _field5;
        private string _idField;
        private string _parentId;
        private string _rootId;
        private int _branchNo;
        private int _positionNo;
        private string _identifierId;
        private string _identifierName;
        private string _iconCode;
        private int _nodeType = 1;
        private string _objectTypeId;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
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

        public string ParentID
        {
            get => _parentId;
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged(nameof(ParentID));
                }
            }
        }

        public string RootID
        {
            get => _rootId;
            set
            {
                if (_rootId != value)
                {
                    _rootId = value;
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
            get => _identifierId;
            set
            {
                if (_identifierId != value)
                {
                    _identifierId = value;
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
            get => _objectTypeId;
            set
            {
                if (_objectTypeId != value)
                {
                    _objectTypeId = value;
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
    }

}
