using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class EmailConfigRemoteProcesses : INotifyPropertyChanged
    {
        private string _id;
        private string _emailConfigID;
        private string _remoteProcessesID;
        private string _userName;
        private string _remoteProcessesCode;
        private string _remoteProcessesName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        
        [MaxLength(50)]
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

        [MaxLength(50)]
        public string EmailConfigID
        {
            get => _emailConfigID;
            set
            {
                if (_emailConfigID != value)
                {
                    _emailConfigID = value;
                    OnPropertyChanged(nameof(EmailConfigID));
                }
            }
        }

        [MaxLength(50)]
        public string RemoteProcessesID
        {
            get => _remoteProcessesID;
            set
            {
                if (_remoteProcessesID != value)
                {
                    _remoteProcessesID = value;
                    OnPropertyChanged(nameof(RemoteProcessesID));
                }
            }
        }

        [MaxLength(200)]
        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged(nameof(UserName));
                }
            }
        }

        [MaxLength(50)]
        public string RemoteProcessesCode
        {
            get => _remoteProcessesCode;
            set
            {
                if (_remoteProcessesCode != value)
                {
                    _remoteProcessesCode = value;
                    OnPropertyChanged(nameof(RemoteProcessesCode));
                }
            }
        }

        [MaxLength(200)]
        public string RemoteProcessesName
        {
            get => _remoteProcessesName;
            set
            {
                if (_remoteProcessesName != value)
                {
                    _remoteProcessesName = value;
                    OnPropertyChanged(nameof(RemoteProcessesName));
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
