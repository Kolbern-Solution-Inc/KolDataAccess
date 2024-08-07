using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemData
{
    public class Customer : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string? _name;
        private string? _dbid;
        private string? _line1;
        private string? _line2;
        private string? _line3;
        private string? _province;
        private string? _cityID;
        private string? _cityCode;
        private string? _cityName;
        private string? _countryName;
        private string? _zip;
        private string? _phone1;
        private string? _phone2;
        private string? _phone3;
        private string? _fax1;
        private string? _fax2;
        private string? _website;
        private string? _email;
        private string? _currencyID;
        private string? _currencyCode;
        private string? _currencyName;
        private string? _trn;
        private string? _licenseExpiry;
        private bool _attachmentExists;
        private string? _description;
        private string? _dbIdentityID;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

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

        public string? Name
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

        public string? DBID
        {
            get => _dbid;
            set
            {
                if (_dbid != value)
                {
                    _dbid = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Line1
        {
            get => _line1;
            set
            {
                if (_line1 != value)
                {
                    _line1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Line2
        {
            get => _line2;
            set
            {
                if (_line2 != value)
                {
                    _line2 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Line3
        {
            get => _line3;
            set
            {
                if (_line3 != value)
                {
                    _line3 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Province
        {
            get => _province;
            set
            {
                if (_province != value)
                {
                    _province = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CityID
        {
            get => _cityID;
            set
            {
                if (_cityID != value)
                {
                    _cityID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CityCode
        {
            get => _cityCode;
            set
            {
                if (_cityCode != value)
                {
                    _cityCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CityName
        {
            get => _cityName;
            set
            {
                if (_cityName != value)
                {
                    _cityName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CountryName
        {
            get => _countryName;
            set
            {
                if (_countryName != value)
                {
                    _countryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Zip
        {
            get => _zip;
            set
            {
                if (_zip != value)
                {
                    _zip = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Phone1
        {
            get => _phone1;
            set
            {
                if (_phone1 != value)
                {
                    _phone1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Phone2
        {
            get => _phone2;
            set
            {
                if (_phone2 != value)
                {
                    _phone2 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Phone3
        {
            get => _phone3;
            set
            {
                if (_phone3 != value)
                {
                    _phone3 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Fax1
        {
            get => _fax1;
            set
            {
                if (_fax1 != value)
                {
                    _fax1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Fax2
        {
            get => _fax2;
            set
            {
                if (_fax2 != value)
                {
                    _fax2 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Website
        {
            get => _website;
            set
            {
                if (_website != value)
                {
                    _website = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CurrencyID
        {
            get => _currencyID;
            set
            {
                if (_currencyID != value)
                {
                    _currencyID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CurrencyCode
        {
            get => _currencyCode;
            set
            {
                if (_currencyCode != value)
                {
                    _currencyCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? CurrencyName
        {
            get => _currencyName;
            set
            {
                if (_currencyName != value)
                {
                    _currencyName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? TRN
        {
            get => _trn;
            set
            {
                if (_trn != value)
                {
                    _trn = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? LicenseExpiry
        {
            get => _licenseExpiry;
            set
            {
                if (_licenseExpiry != value)
                {
                    _licenseExpiry = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool AttachmentExists
        {
            get => (bool)_attachmentExists;
            set
            {
                if (_attachmentExists != value)
                {
                    _attachmentExists = value;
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

        public string? DBIdentityID
        {
            get => _dbIdentityID;
            set
            {
                if (_dbIdentityID != value)
                {
                    _dbIdentityID = value;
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

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
