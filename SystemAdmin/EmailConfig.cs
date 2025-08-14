using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace KolbernMLA.KolDataAccess.SystemAdmin
{
 

    public class EmailConfig : INotifyPropertyChanged
    {
        private string _id;
        private string _dbIdentitiId;
        private string _dbIdentityCode;
        private string _dbIdentityName;
        private string _protocolTypeId;
        private string _protocolTypeCode;
        private string _protocolTypeName;
        private string _senderEmail;
        private string _smtpServer;
        private int _port;
        private bool _requireAuthentication;
        private string _userName;
        private string _password;
        private string _apiKey;
        private string _filepathIn;
        private string _filepathOut;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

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
        public string DBIdentitiID
        {
            get => _dbIdentitiId;
            set
            {
                if (_dbIdentitiId != value)
                {
                    _dbIdentitiId = value;
                    OnPropertyChanged(nameof(DBIdentitiID));
                }
            }
        }

        [MaxLength(50)]
        public string DBIdentityCode
        {
            get => _dbIdentityCode;
            set
            {
                if (_dbIdentityCode != value)
                {
                    _dbIdentityCode = value;
                    OnPropertyChanged(nameof(DBIdentityCode));
                }
            }
        }

        [MaxLength(200)]
        public string DBIdentityName
        {
            get => _dbIdentityName;
            set
            {
                if (_dbIdentityName != value)
                {
                    _dbIdentityName = value;
                    OnPropertyChanged(nameof(DBIdentityName));
                }
            }
        }

        [MaxLength(50)]
        public string ProtocolTypeID
        {
            get => _protocolTypeId;
            set
            {
                if (_protocolTypeId != value)
                {
                    _protocolTypeId = value;
                    OnPropertyChanged(nameof(ProtocolTypeID));
                }
            }
        }

        [MaxLength(50)]
        public string ProtocolTypeCode
        {
            get => _protocolTypeCode;
            set
            {
                if (_protocolTypeCode != value)
                {
                    _protocolTypeCode = value;
                    OnPropertyChanged(nameof(ProtocolTypeCode));
                }
            }
        }

        [MaxLength(200)]
        public string ProtocolTypeName
        {
            get => _protocolTypeName;
            set
            {
                if (_protocolTypeName != value)
                {
                    _protocolTypeName = value;
                    OnPropertyChanged(nameof(ProtocolTypeName));
                }
            }
        }

        [MaxLength(200)]
        public string SenderEmail
        {
            get => _senderEmail;
            set
            {
                if (_senderEmail != value)
                {
                    _senderEmail = value;
                    OnPropertyChanged(nameof(SenderEmail));
                }
            }
        }

        [MaxLength(200)]
        public string SMTPServer
        {
            get => _smtpServer;
            set
            {
                if (_smtpServer != value)
                {
                    _smtpServer = value;
                    OnPropertyChanged(nameof(SMTPServer));
                }
            }
        }

        public int Port
        {
            get => _port;
            set
            {
                if (_port != value)
                {
                    _port = value;
                    OnPropertyChanged(nameof(Port));
                }
            }
        }

        public bool RequireAuthentication
        {
            get => _requireAuthentication;
            set
            {
                if (_requireAuthentication != value)
                {
                    _requireAuthentication = value;
                    OnPropertyChanged(nameof(RequireAuthentication));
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
        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

        [MaxLength(200)]
        public string ApiKey
        {
            get => _apiKey;
            set
            {
                if (_apiKey != value)
                {
                    _apiKey = value;
                    OnPropertyChanged(nameof(ApiKey));
                }
            }
        }

        [MaxLength(200)]
        public string FilepathIN
        {
            get => _filepathIn;
            set
            {
                if (_filepathIn != value)
                {
                    _filepathIn = value;
                    OnPropertyChanged(nameof(FilepathIN));
                }
            }
        }

        [MaxLength(200)]
        public string FilepathOUT
        {
            get => _filepathOut;
            set
            {
                if (_filepathOut != value)
                {
                    _filepathOut = value;
                    OnPropertyChanged(nameof(FilepathOUT));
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
                    OnPropertyChanged(nameof(Description));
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

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
