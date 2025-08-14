using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    

    public class Province : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _countryID;
        private string _countryCode;
        private string _countryName;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; NotifyPropertyChanged(); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; NotifyPropertyChanged(); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; NotifyPropertyChanged(); }
        }

        public string CountryID
        {
            get { return _countryID; }
            set { _countryID = value; NotifyPropertyChanged(); }
        }

        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; NotifyPropertyChanged(); }
        }

        public string CountryName
        {
            get { return _countryName; }
            set { _countryName = value; NotifyPropertyChanged(); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; NotifyPropertyChanged(); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; NotifyPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
