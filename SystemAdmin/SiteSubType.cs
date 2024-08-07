using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class SiteSubType : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private int _positionNo;
        private string _siteTypeID;
        private string _siteTypeCode;
        private string _siteTypeName;
        private string _identifierID;
        private string _identifierName;
        private string _iconCode;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

     

        public string ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get { return _code; }
            set
            {
                if (_code != value)
                {
                    _code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set
            {
                if (_positionNo != value)
                {
                    _positionNo = value;
                    OnPropertyChanged(nameof(PositionNo));
                }
            }
        }

        public string SiteTypeID
        {
            get { return _siteTypeID; }
            set
            {
                if (_siteTypeID != value)
                {
                    _siteTypeID = value;
                    OnPropertyChanged(nameof(SiteTypeID));
                }
            }
        }

        public string SiteTypeCode
        {
            get { return _siteTypeCode; }
            set
            {
                if (_siteTypeCode != value)
                {
                    _siteTypeCode = value;
                    OnPropertyChanged(nameof(SiteTypeCode));
                }
            }
        }

        public string SiteTypeName
        {
            get { return _siteTypeName; }
            set
            {
                if (_siteTypeName != value)
                {
                    _siteTypeName = value;
                    OnPropertyChanged(nameof(SiteTypeName));
                }
            }
        }

        public string IdentifierID
        {
            get { return _identifierID; }
            set
            {
                if (_identifierID != value)
                {
                    _identifierID = value;
                    OnPropertyChanged(nameof(IdentifierID));
                }
            }
        }

        public string IdentifierName
        {
            get { return _identifierName; }
            set
            {
                if (_identifierName != value)
                {
                    _identifierName = value;
                    OnPropertyChanged(nameof(IdentifierName));
                }
            }
        }

        public string IconCode
        {
            get { return _iconCode; }
            set
            {
                if (_iconCode != value)
                {
                    _iconCode = value;
                    OnPropertyChanged(nameof(IconCode));
                }
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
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
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
