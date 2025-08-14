using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
    public class RegulationHierarchy : INotifyPropertyChanged
    {
        private string _uid;
        private string _id;
        private string _name;
        private string _field3;
        private string _field4;
        private string _idField;
        private string _foreignID;
        private string _foreignName;
        private string _selfID;
        private string _parentUID;
        private string _parentID;
        private string _rootUID;
        private string _rootID;
        private int _branchNo;
        private int _positionNo;
        private string _iconCode;
        private int _nodeType;
        private string _objectTypeID;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string UID
        {
            get { return _uid; }
            set { _uid = value; NotifyPropertyChanged(); }
        }

        public string ID
        {
            get { return _id; }
            set { _id = value; NotifyPropertyChanged(); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; NotifyPropertyChanged(); }
        }

        public string Field3
        {
            get { return _field3; }
            set { _field3 = value; NotifyPropertyChanged(); }
        }

        public string Field4
        {
            get { return _field4; }
            set { _field4 = value; NotifyPropertyChanged(); }
        }

        public string IDField
        {
            get { return _idField; }
            set { _idField = value; NotifyPropertyChanged(); }
        }

        public string ForeignID
        {
            get { return _foreignID; }
            set { _foreignID = value; NotifyPropertyChanged(); }
        }

        public string ForeignName
        {
            get { return _foreignName; }
            set { _foreignName = value; NotifyPropertyChanged(); }
        }

        public string SelfID
        {
            get { return _selfID; }
            set { _selfID = value; NotifyPropertyChanged(); }
        }

        public string ParentUID
        {
            get { return _parentUID; }
            set { _parentUID = value; NotifyPropertyChanged(); }
        }

        public string ParentID
        {
            get { return _parentID; }
            set { _parentID = value; NotifyPropertyChanged(); }
        }

        public string RootUID
        {
            get { return _rootUID; }
            set { _rootUID = value; NotifyPropertyChanged(); }
        }

        public string RootID
        {
            get { return _rootID; }
            set { _rootID = value; NotifyPropertyChanged(); }
        }

        public int BranchNo
        {
            get { return _branchNo; }
            set { _branchNo = value; NotifyPropertyChanged(); }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; NotifyPropertyChanged(); }
        }

        public string IconCode
        {
            get { return _iconCode; }
            set { _iconCode = value; NotifyPropertyChanged(); }
        }

        public int NodeType
        {
            get { return _nodeType; }
            set { _nodeType = value; NotifyPropertyChanged(); }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeID; }
            set { _objectTypeID = value; NotifyPropertyChanged(); }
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
