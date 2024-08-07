using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
   
    public class PerformanceCriteria : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _foreignID;
        private string _foreignCode;
        private string _perfCriteriaGroupName;
        private int _field3;
        private string _parentID;
        private string _rootID;
        private int _branchNo;
        private int _positionNo;
        private bool _hasDescChanged;
        private bool _isDescMore;
        private string _description;
        private int _deleteIndexer;

        public event PropertyChangedEventHandler PropertyChanged;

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

        public string Code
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

        public string ForeignID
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

        public string ForeignCode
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

        public string PerfCriteriaGroupName
        {
            get => _perfCriteriaGroupName;
            set
            {
                if (_perfCriteriaGroupName != value)
                {
                    _perfCriteriaGroupName = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Field3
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

        public string ParentID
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

        public string RootID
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

        public int BranchNo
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

        public int PositionNo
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

        public bool HasDescChanged
        {
            get => _hasDescChanged;
            set
            {
                if (_hasDescChanged != value)
                {
                    _hasDescChanged = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsDescMore
        {
            get => _isDescMore;
            set
            {
                if (_isDescMore != value)
                {
                    _isDescMore = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public int DeleteIndexer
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

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
