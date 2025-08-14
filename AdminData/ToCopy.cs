
using System;
using System.ComponentModel;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class ToCopy : INotifyPropertyChanged
        {
            private string _id;
            private string _property;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";
            private bool _defaultChecked;

            public string ID
            {
                get { return _id; }
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        NotifyPropertyChanged(nameof(ID));
                    }
                }
            }

            public string Property
            {
                get { return _property; }
                set
                {
                    if (_property != value)
                    {
                        _property = value;
                        NotifyPropertyChanged(nameof(Property));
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
                        NotifyPropertyChanged(nameof(DeleteIndexer));
                    }
                }
            }

            public bool DefaultChecked
            {
                get { return _defaultChecked; }
                set
                {
                    if (_defaultChecked != value)
                    {
                        _defaultChecked = value;
                        NotifyPropertyChanged(nameof(DefaultChecked));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void NotifyPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


