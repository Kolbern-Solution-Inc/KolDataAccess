using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class EquipmentTemplate : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _parentId;
        private string _rootId;
        private int? _branchNo;
        private int? _positionNo;
        private string _equipmentTypeId;
        private string _equipmentTypeCode;
        private string _equipmentTypeName;
        private string _templateId;
        private string _identifierId;
        private int _nodeType;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        [Required]
        [MaxLength(50)]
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

        [Required]
        [MaxLength(50)]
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

        [Required]
        [MaxLength(200)]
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

        [MaxLength(50)]
        public string ParentID
        {
            get => _parentId;
            set
            {
                if (_parentId != value)
                {
                    _parentId = value;
                    OnPropertyChanged();
                }
            }
        }

        [MaxLength(50)]
        public string RootID
        {
            get => _rootId;
            set
            {
                if (_rootId != value)
                {
                    _rootId = value;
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

        [Required]
        [MaxLength(50)]
        public string EquipmentTypeID
        {
            get => _equipmentTypeId;
            set
            {
                if (_equipmentTypeId != value)
                {
                    _equipmentTypeId = value;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        [MaxLength(50)]
        public string EquipmentTypeCode
        {
            get => _equipmentTypeCode;
            set
            {
                if (_equipmentTypeCode != value)
                {
                    _equipmentTypeCode = value;
                    OnPropertyChanged();
                }
            }
        }

        [MaxLength(200)]
        public string EquipmentTypeName
        {
            get => _equipmentTypeName;
            set
            {
                if (_equipmentTypeName != value)
                {
                    _equipmentTypeName = value;
                    OnPropertyChanged();
                }
            }
        }

        [MaxLength(50)]
        public string TemplateID
        {
            get => _templateId;
            set
            {
                if (_templateId != value)
                {
                    _templateId = value;
                    OnPropertyChanged();
                }
            }
        }

        [MaxLength(50)]
        public string IdentifierID
        {
            get => _identifierId;
            set
            {
                if (_identifierId != value)
                {
                    _identifierId = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        [MaxLength(2147483647)]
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

        [MaxLength(50)]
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
