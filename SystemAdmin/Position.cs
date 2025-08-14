using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class Position : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private int _positionNo;
        private bool _isBarrier;
        private string? _identifierName;
        private string? _iconCode;
        private string? _description;
        private string _identifierID;
        private bool? _isDefault;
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

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public bool IsBarrier
        {
            get { return _isBarrier; }
            set { _isBarrier = value; OnPropertyChanged(nameof(IsBarrier)); }
        }

        public string? IdentifierName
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

        public string IdentifierID
        {
            get { return _identifierID; }
            set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

       /* public bool? IsDefault
        {
            get { return _isDefault; }
            set { _isDefault = value; OnPropertyChanged(nameof(IsDefault)); }
        }*/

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
