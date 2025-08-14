using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   

    public class EmailConfigETAT : INotifyPropertyChanged
    {
        private string id;
        private string emailConfigID;
        private string emailTypeAlertTypeID;
        private string senderEmail;
        private string userName;
        private string emailConfigDescription;
        private string emailTypeName;
        private string alertTypeCode;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";


        [MaxLength(50)]
        public string ID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        [MaxLength(50)]
        public string EmailConfigID
        {
            get => emailConfigID;
            set
            {
                if (emailConfigID != value)
                {
                    emailConfigID = value;
                    OnPropertyChanged(nameof(EmailConfigID));
                }
            }
        }

        [MaxLength(50)]
        public string EmailTypeAlertTypeID
        {
            get => emailTypeAlertTypeID;
            set
            {
                if (emailTypeAlertTypeID != value)
                {
                    emailTypeAlertTypeID = value;
                    OnPropertyChanged(nameof(EmailTypeAlertTypeID));
                }
            }
        }

        [MaxLength(200)]
        public string SenderEmail
        {
            get => senderEmail;
            set
            {
                if (senderEmail != value)
                {
                    senderEmail = value;
                    OnPropertyChanged(nameof(SenderEmail));
                }
            }
        }

        [MaxLength(200)]
        public string UserName
        {
            get => userName;
            set
            {
                if (userName != value)
                {
                    userName = value;
                    OnPropertyChanged(nameof(UserName));
                }
            }
        }

        [MaxLength(2147483647)]
        public string EmailConfigDescription
        {
            get => emailConfigDescription;
            set
            {
                if (emailConfigDescription != value)
                {
                    emailConfigDescription = value;
                    OnPropertyChanged(nameof(EmailConfigDescription));
                }
            }
        }

        [MaxLength(200)]
        public string EmailTypeName
        {
            get => emailTypeName;
            set
            {
                if (emailTypeName != value)
                {
                    emailTypeName = value;
                    OnPropertyChanged(nameof(EmailTypeName));
                }
            }
        }

        [MaxLength(50)]
        public string AlertTypeCode
        {
            get => alertTypeCode;
            set
            {
                if (alertTypeCode != value)
                {
                    alertTypeCode = value;
                    OnPropertyChanged(nameof(AlertTypeCode));
                }
            }
        }

        [MaxLength(50)]
        public string DeleteIndexer
        {
            get => deleteIndexer;
            set
            {
                if (deleteIndexer != value)
                {
                    deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
