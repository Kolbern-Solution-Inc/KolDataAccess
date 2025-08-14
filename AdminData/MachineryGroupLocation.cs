using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class MachineryGroupLocation : INotifyPropertyChanged
        {
            private string _id;
            private string _machineryGroupID;
            private string _machineryGroupCode;
            private string _locationID;
            private string _locationName;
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

            public string MachineryGroupID
            {
                get { return _machineryGroupID; }
                set
                {
                    if (_machineryGroupID != value)
                    {
                        _machineryGroupID = value;
                        OnPropertyChanged(nameof(MachineryGroupID));
                    }
                }
            }

            public string MachineryGroupCode
            {
                get { return _machineryGroupCode; }
                set
                {
                    if (_machineryGroupCode != value)
                    {
                        _machineryGroupCode = value;
                        OnPropertyChanged(nameof(MachineryGroupCode));
                    }
                }
            }

            public string LocationID
            {
                get { return _locationID; }
                set
                {
                    if (_locationID != value)
                    {
                        _locationID = value;
                        OnPropertyChanged(nameof(LocationID));
                    }
                }
            }

            public string LocationName
            {
                get { return _locationName; }
                set
                {
                    if (_locationName != value)
                    {
                        _locationName = value;
                        OnPropertyChanged(nameof(LocationName));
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

