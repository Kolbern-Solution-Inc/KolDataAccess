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
  
    public class Legal : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _objectTypeID;
        private string _objectTypeCode;
        private string _objectTypeName;
        private string _description;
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

        public string ObjectTypeID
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

        public string ObjectTypeCode
        {
            get => _objectTypeCode;
            set
            {
                if (_objectTypeCode != value)
                {
                    _objectTypeCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ObjectTypeName
        {
            get => _objectTypeName;
            set
            {
                if (_objectTypeName != value)
                {
                    _objectTypeName = value;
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
