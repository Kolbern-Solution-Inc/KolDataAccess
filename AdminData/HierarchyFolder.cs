using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class HierarchyFolder : INotifyPropertyChanged
    {
        private string _id;
        private string _name;
        private string _folderTypeId;
        private string _folderTypeCode;
        private string _folderTypeName;
        private string _parentId;
        private string _rootId;
        private int _branchNo;
        private int _positionNo;
        private string _identifierId;
        private string _identifierName;
        private string _foreignId;
        private string _iconCode;
        private int _nodeType;
        private string _description;
        private int _excelLineNo;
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

        public string FolderTypeID
        {
            get { return _folderTypeId; }
            set { _folderTypeId = value; OnPropertyChanged(nameof(FolderTypeID)); }
        }

        public string FolderTypeCode
        {
            get { return _folderTypeCode; }
            set { _folderTypeCode = value; OnPropertyChanged(nameof(FolderTypeCode)); }
        }

        public string FolderTypeName
        {
            get { return _folderTypeName; }
            set { _folderTypeName = value; OnPropertyChanged(nameof(FolderTypeName)); }
        }

        public string ParentID
        {
            get { return _parentId; }
            set { _parentId = value; OnPropertyChanged(nameof(ParentID)); }
        }

        public string RootID
        {
            get { return _rootId; }
            set { _rootId = value; OnPropertyChanged(nameof(RootID)); }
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

        public string IdentifierID
        {
            get { return _identifierId; }
            set { _identifierId = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

        public string IdentifierName
        {
            get { return _identifierName; }
            set { _identifierName = value; OnPropertyChanged(nameof(IdentifierName)); }
        }

        public string ForeignID
        {
            get { return _foreignId; }
            set { _foreignId = value; OnPropertyChanged(nameof(ForeignID)); }
        }

        public string IconCode
        {
            get { return _iconCode; }
            set { _iconCode = value; OnPropertyChanged(nameof(IconCode)); }
        }

        public int NodeType
        {
            get { return _nodeType; }
            set { _nodeType = value; OnPropertyChanged(nameof(NodeType)); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public int ExcelLineNo
        {
            get { return _excelLineNo; }
            set { _excelLineNo = value; OnPropertyChanged(nameof(ExcelLineNo)); }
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
