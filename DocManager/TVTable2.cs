using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.DocManager
{


    public class TVTable2 : INotifyPropertyChanged
    {
        private string _uid;
        private string _id;
        private string _code;
        private string _name;
        private string _field3;
        private string _field4;
        private string _field5;
        private string _idField;
        private string _foreignId;
        private string _foreignCode;
        private string _foreignName;
        private string _selfId;
        private string _parentUid;
        private string _parentId;
        private string _rootUid;
        private string _rootId;
        private int _branchNo;
        private int _positionNo;
        private string _identifierId;
        private string _identifierName;
        private string _iconCode;
        private int _nodeType;
        private string _objectTypeId;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string UID
        {
            get { return _uid; }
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
            get { return _id; }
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
            get { return _code; }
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
            get { return _name; }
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
            get { return _field3; }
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
            get { return _field4; }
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
            get { return _field5; }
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
            get { return _idField; }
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
            get { return _foreignId; }
            set
            {
                if (_foreignId != value)
                {
                    _foreignId = value;
                    OnPropertyChanged(nameof(ForeignID));
                }
            }
        }

        public string ForeignCode
        {
            get { return _foreignCode; }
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
            get { return _foreignName; }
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
            get { return _selfId; }
            set
            {
                if (_selfId != value)
                {
                    _selfId = value;
                    OnPropertyChanged(nameof(SelfID));
                }
            }
        }

        public string ParentUID
        {
            get { return _parentUid; }
            set
            {
                if (_parentUid != value)
                {
                    _parentUid = value;
                    OnPropertyChanged(nameof(ParentUID));
                }
            }
        }

        public string ParentID
        {
            get { return _parentId; }
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged(nameof(ParentID));
                }
            }
        }

        public string RootUID
        {
            get { return _rootUid; }
            set
            {
                if (_rootUid != value)
                {
                    _rootUid = value;
                    OnPropertyChanged(nameof(RootUID));
                }
            }
        }

        public string RootID
        {
            get { return _rootId; }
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
            get { return _branchNo; }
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
            get { return _positionNo; }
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
            get { return _identifierId; }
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
            get { return _identifierName; }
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
            get { return _iconCode; }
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
            get { return _nodeType; }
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
            get { return _objectTypeId; }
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
            get { return _description; }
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
            get { return _deleteIndexer; }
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
