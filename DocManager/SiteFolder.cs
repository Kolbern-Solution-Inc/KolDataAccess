using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.DocManager
{
    public class SiteFolder : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _field3;
        private string _field4;
        private string _idField;
        private string _parentID;
        private string _rootID;
        private int _branchNo;
        private int _positionNo;
        private string _foreignID;
        private string _foreignCode;
        private string _selfID;
        private string _identifierID;
        private string _identifierName;
        private string _iconCode;
        private string _objectTypeID;
        private bool _isDescMore;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";
        private string _audit1;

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

        public string Field3
        {
            get { return _field3; }
            set { _field3 = value; OnPropertyChanged(nameof(Field3)); }
        }

        public string Field4
        {
            get { return _field4; }
            set { _field4 = value; OnPropertyChanged(nameof(Field4)); }
        }

        public string IDField
        {
            get { return _idField; }
            set { _idField = value; OnPropertyChanged(nameof(IDField)); }
        }

        public string ParentID
        {
            get { return _parentID; }
            set { _parentID = value; OnPropertyChanged(nameof(ParentID)); }
        }

        public string RootID
        {
            get { return _rootID; }
            set { _rootID = value; OnPropertyChanged(nameof(RootID)); }
        }

        public int BranchNo
        {
            get { return _branchNo; }
            set { _branchNo = value; OnPropertyChanged(nameof(BranchNo)); }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public string ForeignID
        {
            get { return _foreignID; }
            set { _foreignID = value; OnPropertyChanged(nameof(ForeignID)); }
        }

        public string ForeignCode
        {
            get { return _foreignCode; }
            set { _foreignCode = value; OnPropertyChanged(nameof(ForeignCode)); }
        }

        public string SelfID
        {
            get { return _selfID; }
            set { _selfID = value; OnPropertyChanged(nameof(SelfID)); }
        }

        public string IdentifierID
        {
            get { return _identifierID; }
            set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

        public string IdentifierName
        {
            get { return _identifierName; }
            set { _identifierName = value; OnPropertyChanged(nameof(IdentifierName)); }
        }

        public string IconCode
        {
            get { return _iconCode; }
            set { _iconCode = value; OnPropertyChanged(nameof(IconCode)); }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeID; }
            set { _objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
        }

        public bool IsDescMore
        {
            get { return _isDescMore; }
            set { _isDescMore = value; OnPropertyChanged(nameof(IsDescMore)); }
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

        public string Audit1
        {
            get
            {
                return _audit1;

            }
            set { _audit1 = value; OnPropertyChanged(nameof(Audit1)); }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {

        }
    }

}