using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class City : INotifyPropertyChanged
    {
        private string id;
        private string? code;
        private string name;
        private string? phoneCode;
        private string? provinceID;
        private string? provinceCode;
        private string? provinceName;
        private string? countryID;
        private string? countryCode;
        private string? countryName;
        private string? latitude;
        private string? longitude;
        private string? timezone;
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

        public string? ProvinceID
        {
            get { return provinceID; }
            set
            {
                if (provinceID != value)
                {
                    provinceID = value;
                    OnPropertyChanged(nameof(ProvinceID));
                }
            }
        }

        public string? ProvinceCode
        {
            get { return provinceCode; }
            set
            {
                if (provinceCode != value)
                {
                    provinceCode = value;
                    OnPropertyChanged(nameof(ProvinceCode));
                }
            }
        }

        public string? ProvinceName
        {
            get { return provinceName; }
            set
            {
                if (provinceName != value)
                {
                    provinceName = value;
                    OnPropertyChanged(nameof(ProvinceName));
                }
            }
        }

        public string? CountryID
        {
            get { return countryID; }
            set
            {
                if (countryID != value)
                {
                    countryID = value;
                    OnPropertyChanged(nameof(CountryID));
                }
            }
        }

        public string? CountryCode
        {
            get { return countryCode; }
            set
            {
                if (countryCode != value)
                {
                    countryCode = value;
                    OnPropertyChanged(nameof(CountryCode));
                }
            }
        }

        public string? CountryName
        {
            get { return countryName; }
            set
            {
                if (countryName != value)
                {
                    countryName = value;
                    OnPropertyChanged(nameof(CountryName));
                }
            }
        }

        public string? Latitude
        {
            get { return latitude; }
            set
            {
                if (latitude != value)
                {
                    latitude = value;
                    OnPropertyChanged(nameof(Latitude));
                }
            }
        }

        public string? Longitude
        {
            get { return longitude; }
            set
            {
                if (longitude != value)
                {
                    longitude = value;
                    OnPropertyChanged(nameof(Longitude));
                }
            }
        }

        public string? Timezone
        {
            get { return timezone; }
            set
            {
                if (timezone != value)
                {
                    timezone = value;
                    OnPropertyChanged(nameof(Timezone));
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
