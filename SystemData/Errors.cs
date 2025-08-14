using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

        public class Errors : INotifyPropertyChanged
        {
            private string _id;
            private string? _columnName;
            private string? _columnValue;
            private string? _userId;
            private int? _errorNumber;
            private string? _errorMsg;
            private int? _stErrorNumber;
            private string? _stErrorMsg;
            private string? _dateCreated;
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

            public string? ColumnName
            {
                get { return _columnName; }
                set
                {
                    if (_columnName != value)
                    {
                        _columnName = value;
                        OnPropertyChanged(nameof(ColumnName));
                    }
                }
            }

            public string? ColumnValue
            {
                get { return _columnValue; }
                set
                {
                    if (_columnValue != value)
                    {
                        _columnValue = value;
                        OnPropertyChanged(nameof(ColumnValue));
                    }
                }
            }

            public string UserID
            {
                get { return _userId; }
                set
                {
                    if (_userId != value)
                    {
                        _userId = value;
                        OnPropertyChanged(nameof(UserID));
                    }
                }
            }

            public int? ErrorNumber
            {
                get { return _errorNumber; }
                set
                {
                    if (_errorNumber != value)
                    {
                        _errorNumber = value;
                        OnPropertyChanged(nameof(ErrorNumber));
                    }
                }
            }

            public string? ErrorMsg
            {
                get { return _errorMsg; }
                set
                {
                    if (_errorMsg != value)
                    {
                        _errorMsg = value;
                        OnPropertyChanged(nameof(ErrorMsg));
                    }
                }
            }

            public int? STErrorNumber
            {
                get { return _stErrorNumber; }
                set
                {
                    if (_stErrorNumber != value)
                    {
                        _stErrorNumber = value;
                        OnPropertyChanged(nameof(STErrorNumber));
                    }
                }
            }

            public string? STErrorMsg
            {
                get { return _stErrorMsg; }
                set
                {
                    if (_stErrorMsg != value)
                    {
                        _stErrorMsg = value;
                        OnPropertyChanged(nameof(STErrorMsg));
                    }
                }
            }

            public string? DateCreated
            {
                get { return _dateCreated; }
                set
                {
                    if (_dateCreated != value)
                    {
                        _dateCreated = value;
                        OnPropertyChanged(nameof(DateCreated));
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
