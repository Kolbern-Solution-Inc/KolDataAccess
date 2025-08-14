using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class MachineryGroup : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _imageFileName;
        private int? _positionNo;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        public string Code
        {
            get { return _code; }
            set
            {
                _code = value;
                OnPropertyChanged(nameof(Code));
            }
        }

        public string ImageFileName
        {
            get { return _imageFileName; }
            set
            {
                _imageFileName = value;
                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        public int? PositionNo
        {
            get { return _positionNo; }
            set
            {
                _positionNo = value;
                OnPropertyChanged(nameof(PositionNo));
            }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set
            {
                _deleteIndexer = value;
                OnPropertyChanged(nameof(DeleteIndexer));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
