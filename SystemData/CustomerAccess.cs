using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace KolbernMLA.KolDataAccess.SystemData
{
   
 
        public class CustomerAccess : INotifyPropertyChanged
        {
            private string _id;
            private string _customerID;
            private string _accessUID;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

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

            public string CustomerID
            {
                get => _customerID;
                set
                {
                    if (_customerID != value)
                    {
                        _customerID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string AccessUID
            {
                get => _accessUID;
                set
                {
                    if (_accessUID != value)
                    {
                        _accessUID = value;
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

            protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
