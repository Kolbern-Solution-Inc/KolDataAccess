using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class Country : INotifyPropertyChanged
    {
        private string id;
        private string? code;
        private string name;
        private bool isFlagState;
        private string? nationality;
        private string? phoneCode;
        private string? currencyID;
        private string? currencyCode;
        private string? description;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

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

        public string? Code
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

        public bool IsFlagState
        {
            get { return isFlagState; }
            set
            {
                if (isFlagState != value)
                {
                    isFlagState = value;
                    OnPropertyChanged(nameof(IsFlagState));
                }
            }
        }

        public string? Nationality
        {
            get { return nationality; }
            set
            {
                if (nationality != value)
                {
                    nationality = value;
                    OnPropertyChanged(nameof(Nationality));
                }
            }
        }

        public string? PhoneCode
        {
            get { return phoneCode; }
            set
            {
                if (phoneCode != value)
                {
                    phoneCode = value;
                    OnPropertyChanged(nameof(PhoneCode));
                }
            }
        }

        public string? CurrencyID
        {
            get { return currencyID; }
            set
            {
                if (currencyID != value)
                {
                    currencyID = value;
                    OnPropertyChanged(nameof(CurrencyID));
                }
            }
        }

        public string? CurrencyCode
        {
            get { return currencyCode; }
            set
            {
                if (currencyCode != value)
                {
                    currencyCode = value;
                    OnPropertyChanged(nameof(CurrencyCode));
                }
            }
        }

        public string? Description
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

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
