using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  

    public class Crew : INotifyPropertyChanged
    {
        private string _firstName;
        private string _middleName;
        private string _lastName;
        private string _rankCode;
        private string _rankName;
        private string _id;
        private string _rankID;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MiddleName
        {
            get => _middleName;
            set
            {
                if (_middleName != value)
                {
                    _middleName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RankCode
        {
            get => _rankCode;
            set
            {
                if (_rankCode != value)
                {
                    _rankCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RankName
        {
            get => _rankName;
            set
            {
                if (_rankName != value)
                {
                    _rankName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string RankID
        {
            get => _rankID;
            set
            {
                if (_rankID != value)
                {
                    _rankID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DeleteIndexer
        {
            get => _deleteIndexer;
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
                    OnPropertyChanged();
                }
            }
        }
    }

}
