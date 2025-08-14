using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
        public class AccessAccessSystem : INotifyPropertyChanged
        {
            private string _id;
            private string _accessUID;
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
                get { return _id; }
                set
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }

            public string AccessUID
            {
                get { return _accessUID; }
                set
                {
                    _accessUID = value;
                    OnPropertyChanged(nameof(AccessUID));
                }
            }

            public string AccessSystemUID
            {
                get { return _accessSystemUID; }
                set
                {
                    _accessSystemUID = value;
                    OnPropertyChanged(nameof(AccessSystemUID));
                }
            }

            public string ModuleID
            {
                get { return _moduleID; }
                set
                {
                    _moduleID = value;
                    OnPropertyChanged(nameof(ModuleID));
                }
            }

            public string WindowID
            {
                get { return _windowID; }
                set
                {
                    _windowID = value;
                    OnPropertyChanged(nameof(WindowID));
                }
            }

            public string ProcessID
            {
                get { return _processID; }
                set
                {
                    _processID = value;
                    OnPropertyChanged(nameof(ProcessID));
                }
            }

            public string ColumnID
            {
                get { return _columnID; }
                set
                {
                    _columnID = value;
                    OnPropertyChanged(nameof(ColumnID));
                }
            }

            public string AccessRightID
            {
                get { return _accessRightID; }
                set
                {
                    _accessRightID = value;
                    OnPropertyChanged(nameof(AccessRightID));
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

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
