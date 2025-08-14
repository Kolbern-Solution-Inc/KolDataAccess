using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class Account : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string accountTypeID;
        private string accountTypeCode;
        private string description;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get { return code; }
            set
            {
                if (code != value)
                {
                    code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string AccountTypeID
        {
            get { return accountTypeID; }
            set
            {
                if (accountTypeID != value)
                {
                    accountTypeID = value;
                    OnPropertyChanged(nameof(AccountTypeID));
                }
            }
        }

        public string AccountTypeCode
        {
            get { return accountTypeCode; }
            set
            {
                if (accountTypeCode != value)
                {
                    accountTypeCode = value;
                    OnPropertyChanged(nameof(AccountTypeCode));
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (description != value)
                {
                    description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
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

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
