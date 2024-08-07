using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace KolbernMLA.KolDataAccess.SystemData
{
    public class AccessCust : INotifyPropertyChanged
    {
        private string _id;
        private string _uid;
        private string _code;
        private string _name;
        private string _parentID;
        private string _parentUID;
        private string _rootID;
        private string _rootUID;
        private int? _branchNo;
        private int? _positionNo;
        private string _identifierID;
        private string _identifierCode;
        private string _iconCode;
        private int _nodeType = 1;
        private string _description;
        private Guid _deleteIndexer = Guid.Parse("00000000-0000-0000-0000-000000000000");

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string UID
        {
            get => _uid;
            set => SetProperty(ref _uid, value);
        }

        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string ParentID
        {
            get => _parentID;
            set => SetProperty(ref _parentID, value);
        }

        public string ParentUID
        {
            get => _parentUID;
            set => SetProperty(ref _parentUID, value);
        }

        public string RootID
        {
            get => _rootID;
            set => SetProperty(ref _rootID, value);
        }

        public string RootUID
        {
            get => _rootUID;
            set => SetProperty(ref _rootUID, value);
        }

        public int? BranchNo
        {
            get => _branchNo;
            set => SetProperty(ref _branchNo, value);
        }

        public int? PositionNo
        {
            get => _positionNo;
            set => SetProperty(ref _positionNo, value);
        }

        public string IdentifierID
        {
            get => _identifierID;
            set => SetProperty(ref _identifierID, value);
        }

        public string IdentifierCode
        {
            get => _identifierCode;
            set => SetProperty(ref _identifierCode, value);
        }

        public string IconCode
        {
            get => _iconCode;
            set => SetProperty(ref _iconCode, value);
        }

        public int NodeType
        {
            get => _nodeType;
            set => SetProperty(ref _nodeType, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public Guid DeleteIndexer
        {
            get => _deleteIndexer;
            set => SetProperty(ref _deleteIndexer, value);
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
