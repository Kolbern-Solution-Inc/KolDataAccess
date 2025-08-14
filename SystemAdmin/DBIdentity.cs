using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  

    public class DBIdentity : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _dbIdentityTypeID;
        private string _dbIdentityTypeCode;
        private string? _dbIdentityTypeName;
        private bool _isForReplication;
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

        public string DBIdentityTypeID
        {
            get => _dbIdentityTypeID;
            set
            {
                if (_dbIdentityTypeID != value)
                {
                    _dbIdentityTypeID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DBIdentityTypeCode
        {
            get => _dbIdentityTypeCode;
            set
            {
                if (_dbIdentityTypeCode != value)
                {
                    _dbIdentityTypeCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? DBIdentityTypeName
        {
            get => _dbIdentityTypeName;
            set
            {
                if (_dbIdentityTypeName != value)
                {
                    _dbIdentityTypeName = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsForReplication
        {
            get => _isForReplication;
            set
            {
                if (_isForReplication != value)
                {
                    _isForReplication = value;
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
