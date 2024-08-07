using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class Company : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string logo;
        private string status;
        private string line1;
        private string line2;
        private string line3;
        private string province;
        private string cityID;
        private string cityCode;
        private string cityName;
        private string countryName;
        private string zip;
        private string phoneTypeID1;
        private string phoneTypeID2;
        private string phoneTypeID3;
        private string phoneTypeCode1;
        private string phoneTypeCode2;
        private string phoneTypeCode3;
        private string phoneTypeName1;
        private string phoneTypeName2;
        private string phoneTypeName3;
        private string phone1;
        private string phone2;
        private string phone3;
        private string faxTypeID1;
        private string faxTypeID2;
        private string faxTypeCode1;
        private string faxTypeCode2;
        private string faxTypeName1;
        private string faxTypeName2;
        private string fax1;
        private string fax2;
        private string website;
        private string email;
        private string email1;
        private string trn;
        private string vendorSpecializationIDs;
        private string vendorSpecializationCodes;
        private string vendorSpecializationNames;
        private string machineBrandIDs;
        private string machineBrandCodes;
        private string vendorAreaIDs;
        private string vendorAreaNames;
        private string classIDs;
        private string classCodes;
        private string classNames;
        private string phone24Hr;
        private string contact1Pos;
        private string contact2Pos;
        private string skype1;
        private string skype2;
        private bool attachmentExists;
        private string description;
        private int? excelLineNo;
        private string deleteIndexer;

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

        private void OnPropertyChanged(string v)
        {
            throw new NotImplementedException();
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

        public string Logo
        {
            get { return logo; }
            set
            {
                if (logo != value)
                {
                    logo = value;
                    OnPropertyChanged(nameof(Logo));
                }
            }
        }

        public string Status
        {
            get { return status; }
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged(nameof(Status));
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

        public string Province
        {
            get { return province; }
            set
            {
                if (province != value)
                {
                    province = value;
                    OnPropertyChanged(nameof(Province));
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

        public string CityName
        {
            get { return cityName; }
            set
            {
                if (cityName != value)
                {
                    cityName = value;
                    OnPropertyChanged(nameof(CityName));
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

        public string Zip
        {
            get { return zip; }
            set
            {
                if (zip != value)
                {
                    zip = value;
                    OnPropertyChanged(nameof(Zip));
                }
            }
        }

        public string PhoneTypeID1
        {
            get { return phoneTypeID1; }
            set
            {
                if (phoneTypeID1 != value)
                {
                    phoneTypeID1 = value;
                    OnPropertyChanged(nameof(PhoneTypeID1));
                }
            }
        }

        public string PhoneTypeID2
        {
            get { return phoneTypeID2; }
            set
            {
                if (phoneTypeID2 != value)
                {
                    phoneTypeID2 = value;
                    OnPropertyChanged(nameof(PhoneTypeID2));
                }
            }
        }

        public string PhoneTypeID3
        {
            get { return phoneTypeID3; }
            set
            {
                if (phoneTypeID3 != value)
                {
                    phoneTypeID3 = value;
                    OnPropertyChanged(nameof(PhoneTypeID3));
                }
            }
        }

        public string PhoneTypeCode1
        {
            get { return phoneTypeCode1; }
            set
            {
                if (phoneTypeCode1 != value)
                {
                    phoneTypeCode1 = value;
                    OnPropertyChanged(nameof(PhoneTypeCode1));
                }
            }
        }

        public string PhoneTypeCode2
        {
            get { return phoneTypeCode2; }
            set
            {
                if (phoneTypeCode2 != value)
                {
                    phoneTypeCode2 = value;
                    OnPropertyChanged(nameof(PhoneTypeCode2));
                }
            }
        }

        public string PhoneTypeCode3
        {
            get { return phoneTypeCode3; }
            set
            {
                if (phoneTypeCode3 != value)
                {
                    phoneTypeCode3 = value;
                    OnPropertyChanged(nameof(PhoneTypeCode3));
                }
            }
        }

        public string PhoneTypeName1
        {
            get { return phoneTypeName1; }
            set
            {
                if (phoneTypeName1 != value)
                {
                    phoneTypeName1 = value;
                    OnPropertyChanged(nameof(PhoneTypeName1));
                }
            }
        }

        public string PhoneTypeName2
        {
            get { return phoneTypeName2; }
            set
            {
                if (phoneTypeName2 != value)
                {
                    phoneTypeName2 = value;
                    OnPropertyChanged(nameof(PhoneTypeName2));
                }
            }
        }

        public string PhoneTypeName3
        {
            get { return phoneTypeName3; }
            set
            {
                if (phoneTypeName3 != value)
                {
                    phoneTypeName3 = value;
                    OnPropertyChanged(nameof(PhoneTypeName3));
                }
            }
        }

        public string Phone1
        {
            get { return phone1; }
            set
            {
                if (phone1 != value)
                {
                    phone1 = value;
                    OnPropertyChanged(nameof(Phone1));
                }
            }
        }

        public string Phone2
        {
            get { return phone2; }
            set
            {
                if (phone2 != value)
                {
                    phone2 = value;
                    OnPropertyChanged(nameof(Phone2));
                }
            }
        }

        public string Phone3
        {
            get { return phone3; }
            set
            {
                if (phone3 != value)
                {
                    phone3 = value;
                    OnPropertyChanged(nameof(Phone3));
                }
            }
        }

        public string FaxTypeID1
        {
            get { return faxTypeID1; }
            set
            {
                if (faxTypeID1 != value)
                {
                    faxTypeID1 = value;
                    OnPropertyChanged(nameof(FaxTypeID1));
                }
            }
        }

        public string FaxTypeID2
        {
            get { return faxTypeID2; }
            set
            {
                if (faxTypeID2 != value)
                {
                    faxTypeID2 = value;
                    OnPropertyChanged(nameof(FaxTypeID2));
                }
            }
        }

        public string FaxTypeCode1
        {
            get { return faxTypeCode1; }
            set
            {
                if (faxTypeCode1 != value)
                {
                    faxTypeCode1 = value;
                    OnPropertyChanged(nameof(FaxTypeCode1));
                }
            }
        }

        public string FaxTypeCode2
        {
            get { return faxTypeCode2; }
            set
            {
                if (faxTypeCode2 != value)
                {
                    faxTypeCode2 = value;
                    OnPropertyChanged(nameof(FaxTypeCode2));
                }
            }
        }

        public string FaxTypeName1
        {
            get { return faxTypeName1; }
            set
            {
                if (faxTypeName1 != value)
                {
                    faxTypeName1 = value;
                    OnPropertyChanged(nameof(FaxTypeName1));
                }
            }
        }

        public string FaxTypeName2
        {
            get { return faxTypeName2; }
            set
            {
                if (faxTypeName2 != value) { }

            }
        }
    }
}