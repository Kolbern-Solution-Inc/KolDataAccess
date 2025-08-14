using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class Suffix : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private int _positionNo;
        private bool _isPrefix;
        private bool _isActive;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";;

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

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public bool IsPrefix
        {
            get { return _isPrefix; }
            set { _isPrefix = value; OnPropertyChanged(nameof(IsPrefix)); }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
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
