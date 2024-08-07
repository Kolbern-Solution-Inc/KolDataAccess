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

        public class AccessAccessSystemRef : INotifyPropertyChanged
        {
            private string _id;
            private string _accessUID;
            private string _accessRefUID;
            private string _accessSystemUID;
            private string _moduleID;
            private string _windowID;
            private string _processID;
            private string _columnID;
            private string _accessRightID;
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

            public string AccessRefUID
            {
                get => _accessRefUID;
                set
                {
                    if (_accessRefUID != value)
                    {
                        _accessRefUID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string AccessSystemUID
            {
                get => _accessSystemUID;
                set
                {
                    if (_accessSystemUID != value)
                    {
                        _accessSystemUID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string ModuleID
            {
                get => _moduleID;
                set
                {
                    if (_moduleID != value)
                    {
                        _moduleID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string WindowID
            {
                get => _windowID;
                set
                {
                    if (_windowID != value)
                    {
                        _windowID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string ProcessID
            {
                get => _processID;
                set
                {
                    if (_processID != value)
                    {
                        _processID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string ColumnID
            {
                get => _columnID;
                set
                {
                    if (_columnID != value)
                    {
                        _columnID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string AccessRightID
            {
                get => _accessRightID;
                set
                {
                    if (_accessRightID != value)
                    {
                        _accessRightID = value;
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
