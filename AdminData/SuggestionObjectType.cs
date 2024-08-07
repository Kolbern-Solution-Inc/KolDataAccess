using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class SuggestionObjectType : INotifyPropertyChanged
    {
        private string _id;
        private string _suggestionID;
        private string _suggestionCode;
        private string _objectTypeID;
        private string _objectTypeCode;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SuggestionID
        {
            get { return _suggestionID; }
            set
            {
                if (_suggestionID != value)
                {
                    _suggestionID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SuggestionCode
        {
            get { return _suggestionCode; }
            set
            {
                if (_suggestionCode != value)
                {
                    _suggestionCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeID; }
            set
            {
                if (_objectTypeID != value)
                {
                    _objectTypeID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ObjectTypeCode
        {
            get { return _objectTypeCode; }
            set
            {
                if (_objectTypeCode != value)
                {
                    _objectTypeCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
                    OnPropertyChanged();
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
