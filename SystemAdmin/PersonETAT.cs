using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    

    public class PersonETAT : INotifyPropertyChanged
    {
        private string _id;
        private string _personID;
        private string _emailTypeAlertTypeID;
        private string _personName;
        private string _emailTypeID;
        private string _emailTypeName;
        private string _alertTypeID;
        private string _alertTypeCode;
        private bool _isActive;
        private bool _isMngmtAlert;
        private string? _moduleCode;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        [Required, MaxLength(50)]
        public string ID
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        [Required, MaxLength(50)]
        public string PersonID
        {
            get => _personID;
            set
            {
                _personID = value;
                OnPropertyChanged(nameof(PersonID));
            }
        }

        [Required, MaxLength(50)]
        public string EmailTypeAlertTypeID
        {
            get => _emailTypeAlertTypeID;
            set
            {
                _emailTypeAlertTypeID = value;
                OnPropertyChanged(nameof(EmailTypeAlertTypeID));
            }
        }

        [Required, MaxLength(101)]
        public string PersonName
        {
            get => _personName;
            set
            {
                _personName = value;
                OnPropertyChanged(nameof(PersonName));
            }
        }

        [MaxLength(50)]
        public string EmailTypeID
        {
            get => _emailTypeID;
            set
            {
                _emailTypeID = value;
                OnPropertyChanged(nameof(EmailTypeID));
            }
        }

        [MaxLength(200)]
        public string EmailTypeName
        {
            get => _emailTypeName;
            set
            {
                _emailTypeName = value;
                OnPropertyChanged(nameof(EmailTypeName));
            }
        }

        [MaxLength(50)]
        public string AlertTypeID
        {
            get => _alertTypeID;
            set
            {
                _alertTypeID = value;
                OnPropertyChanged(nameof(AlertTypeID));
            }
        }

        [MaxLength(50)]
        public string AlertTypeCode
        {
            get => _alertTypeCode;
            set
            {
                _alertTypeCode = value;
                OnPropertyChanged(nameof(AlertTypeCode));
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged(nameof(IsActive));
            }
        }

        public bool IsMngmtAlert
        {
            get => _isMngmtAlert;
            set
            {
                _isMngmtAlert = value;
                OnPropertyChanged(nameof(IsMngmtAlert));
            }
        }

        [MaxLength(50)]
        public string? ModuleCode
        {
            get => _moduleCode;
            set
            {
                _moduleCode = value;
                OnPropertyChanged(nameof(ModuleCode));
            }
        }

        [Required, MaxLength(50)]
        public string DeleteIndexer
        {
            get => _deleteIndexer;
            set
            {
                _deleteIndexer = value;
                OnPropertyChanged(nameof(DeleteIndexer));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
