using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Security.Cryptography;

namespace KolbernMLA.KolDataAccess.SystemData
{
    public class AccessSystem : INotifyPropertyChanged
    {
        private string _name;
        private string _id;
        private string _UID;
        private string _parentID;
        private string _parentUID;
        private string _rootID;
        private string _rootUID;
        private int? _branchNo;
        private int? _positionNo;
        private string _identifierID;
        private string _identifierCode;
        private string _iconCode;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string UID
        {
            get { return _UID; }
            set { _UID = value; OnPropertyChanged(nameof(UID)); }
        }

        public string ParentID
        {
            get { return _parentID; }
            set { _parentID = value; OnPropertyChanged(nameof(ParentID)); }
        }

        public string ParentUID
        {
            get { return _parentUID; }
            set { _parentUID = value; OnPropertyChanged(nameof(ParentUID)); }
        }

        public string RootID
        {
            get { return _rootID; }
            set { _rootID = value; OnPropertyChanged(nameof(RootID)); }
        }

        public string RootUID
        {
            get { return _rootUID; }
            set { _rootUID = value; OnPropertyChanged(nameof(RootUID)); }
        }

        public int? BranchNo
        {
            get { return _branchNo; }
            set { _branchNo = value; OnPropertyChanged(nameof(BranchNo)); }
        }

        public int? PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public string IdentifierID
        {
            get { return _identifierID; }
            set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

        public string IdentifierCode
        {
            get { return _identifierCode; }
            set { _identifierCode = value; OnPropertyChanged(nameof(IdentifierCode)); }
        }

        public string IconCode
        {
            get { return _iconCode; }
            set { _iconCode = value; OnPropertyChanged(nameof(IconCode)); }
        }

        public string Description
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
