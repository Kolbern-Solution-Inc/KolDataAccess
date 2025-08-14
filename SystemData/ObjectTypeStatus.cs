using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class ObjectTypeStatus : INotifyPropertyChanged
    {
        private string _id;
        private string _objectTypeID;
        private string? _objectTypeCode;
        private string _statusID;
        private string? _statusCode;
        private int _positionNo;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeID; }
            set { _objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
        }

        public string? ObjectTypeCode
        {
            get { return _objectTypeCode; }
            set { _objectTypeCode = value; OnPropertyChanged(nameof(ObjectTypeCode)); }
        }

        public string StatusID
        {
            get { return _statusID; }
            set { _statusID = value; OnPropertyChanged(nameof(StatusID)); }
        }

        public string? StatusCode
        {
            get { return _statusCode; }
            set { _statusCode = value; OnPropertyChanged(nameof(StatusCode)); }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }
 
    }

}
