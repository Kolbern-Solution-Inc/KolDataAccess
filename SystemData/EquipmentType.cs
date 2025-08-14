using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
    

    public class EquipmentType : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string? _name;
        private string? _identifierID;
        private string _identifierCode;
        private string _identifierName;
        private string? _iconCode;
        private string? _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }

        public string? Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string? IdentifierID
        {
            get { return _identifierID; }
            set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

        public string IdentifierCode
        {
            get { return _identifierCode; }
            set { _identifierCode = value; OnPropertyChanged(nameof(IdentifierCode)); }
        }

        public string IdentifierName
        {
            get { return _identifierName; }
            set { _identifierName = value; OnPropertyChanged(nameof(IdentifierName)); }
        }

        public string? IconCode
        {
            get { return _iconCode; }
            set { _iconCode = value; OnPropertyChanged(nameof(IconCode)); }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
