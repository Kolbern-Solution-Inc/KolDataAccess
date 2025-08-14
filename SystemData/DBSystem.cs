using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{


    public class DBSystem : INotifyPropertyChanged
    {
        private string _id;
        private string _dbSystemVersion;
        private DateTime _dbSystemVersionDate;
        private string? _description;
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

        public string DBSystemVersion
        {
            get { return _dbSystemVersion; }
            set
            {
                if (_dbSystemVersion != value)
                {
                    _dbSystemVersion = value;
                    OnPropertyChanged(nameof(DBSystemVersion));
                }
            }
        }

        public DateTime DBSystemVersionDate
        {
            get { return _dbSystemVersionDate; }
            set
            {
                if (_dbSystemVersionDate != value)
                {
                    _dbSystemVersionDate = value;
                    OnPropertyChanged(nameof(DBSystemVersionDate));
                }
            }
        }

        public string? Description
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