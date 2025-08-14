using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class CityReg
    {
        private string id;
        private string code;
        private string name;
        private string provinceID;
        private string provinceCode;
        private string provinceName;
        private string countryID;
        private string countryCode;
        private string countryName;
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

        public string ProvinceID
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

        public string ProvinceCode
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

        public string ProvinceName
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

        public string CountryID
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

        public string CountryCode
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

        public string CountryName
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
