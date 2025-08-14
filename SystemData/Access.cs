using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
   
    public class Access : INotifyPropertyChanged
    {
        private string _id;
        private string _uid;
        private string? _code;
        private string? _name;
        private string? _parentID;
        private string? _parentUID;
        private string? _rootID;
        private string? _rootUID;
        private int? _branchNo;
        private int? _positionNo;
        private string? _identifierID;
        private string? _identifierCode;
        private string? _iconCode;
        private int _nodeType;
        private string? _description;
        private DateTime? _dateCreated;
        private string? _createdBy;
        private DateTime? _dateRevised;
        private string? _revisedBy;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

        public string? Code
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

        public string? Name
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

        public string? ParentID
        {
            get { return _parentID; }
            set
            {
                if (_parentID != value)
                {
                    _parentID = value;
                    OnPropertyChanged(nameof(ParentID));
                }
            }
        }

        public string? ParentUID
        {
            get { return _parentUID; }
            set
            {
                if (_parentUID != value)
                {
                    _parentUID = value;
                    OnPropertyChanged(nameof(ParentUID));
                }
            }
        }

        public string? RootID
        {
            get { return _rootID; }
            set
            {
                if (_rootID != value)
                {
                    _rootID = value;
                    OnPropertyChanged(nameof(RootID));
                }
            }
        }

        public string? RootUID
        {
            get { return _rootUID; }
            set
            {
                if (_rootUID != value)
                {
                    _rootUID = value;
                    OnPropertyChanged(nameof(RootUID));
                }
            }
        }

        public int? BranchNo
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

        public int? PositionNo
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

        public string? IdentifierID
        {
            get { return _identifierID; }
            set
            {
                if (_identifierID != value)
                {
                    _identifierID = value;
                    OnPropertyChanged(nameof(IdentifierID));
                }
            }
        }

        public string? IdentifierCode
        {
            get { return _identifierCode; }
            set
            {
                if (_identifierCode != value)
                {
                    _identifierCode = value;
                    OnPropertyChanged(nameof(IdentifierCode));
                }
            }
        }

        public string? IconCode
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

        public string? Description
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

        public DateTime? DateCreated
        {
            get { return _dateCreated; }
            set
            {
                if (_dateCreated != value)
                {
                    _dateCreated = value;
                    OnPropertyChanged(nameof(DateCreated));
                }
            }
        }

        public string? CreatedBy
        {
            get { return _createdBy; }
            set
            {
                if (_createdBy != value)
                {
                    _createdBy = value;
                    OnPropertyChanged(nameof(CreatedBy));
                }
            }
        }

        public DateTime? DateRevised
        {
            get { return _dateRevised; }
            set
            {
                if (_dateRevised != value)
                {
                    _dateRevised = value;
                    OnPropertyChanged(nameof(DateRevised));
                }
            }
        }

        public string? RevisedBy
        {
            get { return _revisedBy; }
            set
            {
                if (_revisedBy != value)
                {
                    _revisedBy = value;
                    OnPropertyChanged(nameof(RevisedBy));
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
