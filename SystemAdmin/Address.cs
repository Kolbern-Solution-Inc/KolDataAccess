using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    using System.ComponentModel;

    public class Address : INotifyPropertyChanged
    {
        private string id;
        private string line1;
        private string line2;
        private string line3;
        private string cityID;
        private string cityCode;
        private string countryCode;
        private string currencyCode;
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

        public string Line1
        {
            get { return line1; }
            set
            {
                if (line1 != value)
                {
                    line1 = value;
                    OnPropertyChanged(nameof(Line1));
                }
            }
        }

        public string Line2
        {
            get { return line2; }
            set
            {
                if (line2 != value)
                {
                    line2 = value;
                    OnPropertyChanged(nameof(Line2));
                }
            }
        }

        public string Line3
        {
            get { return line3; }
            set
            {
                if (line3 != value)
                {
                    line3 = value;
                    OnPropertyChanged(nameof(Line3));
                }
            }
        }

        public string CityID
        {
            get { return cityID; }
            set
            {
                if (cityID != value)
                {
                    cityID = value;
                    OnPropertyChanged(nameof(CityID));
                }
            }
        }

        public string CityCode
        {
            get { return cityCode; }
            set
            {
                if (cityCode != value)
                {
                    cityCode = value;
                    OnPropertyChanged(nameof(CityCode));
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

        public string CurrencyCode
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
