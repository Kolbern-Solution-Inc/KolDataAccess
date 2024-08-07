using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class Template
    {
        private string _id;
        private string _code;
        private string _name;
        private string _templateTypeID = "9df3a6b5-825e-4fa6-8930-70be5923ddd2";
        private string _templateTypeCode = "Equipment";
        private string _templateTypeName = "Equipment";
        private bool _hasDescChanged = false;
        private bool _isDescMore = false;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value ?? throw new ArgumentNullException(nameof(ID), "ID cannot be null");
                    if (_id.Length > 50) throw new ArgumentException("ID exceeds maximum length of 50");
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
                    _code = value ?? throw new ArgumentNullException(nameof(Code), "Code cannot be null");
                    if (_code.Length > 50) throw new ArgumentException("Code exceeds maximum length of 50");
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
                    _name = value ?? throw new ArgumentNullException(nameof(Name), "Name cannot be null");
                    if (_name.Length > 200) throw new ArgumentException("Name exceeds maximum length of 200");
                    OnPropertyChanged();
                }
            }
        }

        public string TemplateTypeID
        {
            get => _templateTypeID;
            set
            {
                if (_templateTypeID != value)
                {
                    _templateTypeID = value ?? throw new ArgumentNullException(nameof(TemplateTypeID), "TemplateTypeID cannot be null");
                    if (_templateTypeID.Length > 50) throw new ArgumentException("TemplateTypeID exceeds maximum length of 50");
                    OnPropertyChanged();
                }
            }
        }

        public string TemplateTypeCode
        {
            get => _templateTypeCode;
            set
            {
                if (_templateTypeCode != value)
                {
                    _templateTypeCode = value ?? throw new ArgumentNullException(nameof(TemplateTypeCode), "TemplateTypeCode cannot be null");
                    if (_templateTypeCode.Length > 50) throw new ArgumentException("TemplateTypeCode exceeds maximum length of 50");
                    OnPropertyChanged();
                }
            }
        }

        public string TemplateTypeName
        {
            get => _templateTypeName;
            set
            {
                if (_templateTypeName != value)
                {
                    _templateTypeName = value ?? throw new ArgumentNullException(nameof(TemplateTypeName), "TemplateTypeName cannot be null");
                    if (_templateTypeName.Length > 200) throw new ArgumentException("TemplateTypeName exceeds maximum length of 200");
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
                    _description = value ?? throw new ArgumentNullException(nameof(Description), "Description cannot be null");
                    if (_description.Length > int.MaxValue) throw new ArgumentException("Description exceeds maximum length");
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
                    _deleteIndexer = value ?? throw new ArgumentNullException(nameof(DeleteIndexer), "DeleteIndexer cannot be null");
                    if (_deleteIndexer.Length > 50) throw new ArgumentException("DeleteIndexer exceeds maximum length of 50");
                    OnPropertyChanged();
                }
            }
        }
    }
}
