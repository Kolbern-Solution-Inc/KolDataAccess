using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
  public class PerformanceScoring : INotifyPropertyChanged
        {
            private string _id;
            private string _code;
            private string _name;
            private string _perfCriteriaID;
            private string _perfCriteriaCode;
            private string _perfCriteriaName;
            private bool _hasDescChanged;
            private bool _isDescMore;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

            public string Code
            {
                get => _code;
                set
                {
                    if (_code != value)
                    {
                        _code = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string Name
            {
                get => _name;
                set
                {
                    if (_name != value)
                    {
                        _name = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PerfCriteriaID
            {
                get => _perfCriteriaID;
                set
                {
                    if (_perfCriteriaID != value)
                    {
                        _perfCriteriaID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PerfCriteriaCode
            {
                get => _perfCriteriaCode;
                set
                {
                    if (_perfCriteriaCode != value)
                    {
                        _perfCriteriaCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PerfCriteriaName
            {
                get => _perfCriteriaName;
                set
                {
                    if (_perfCriteriaName != value)
                    {
                        _perfCriteriaName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public bool HasDescChanged
            {
                get => _hasDescChanged;
                set
                {
                    if (_hasDescChanged != value)
                    {
                        _hasDescChanged = value;
                        OnPropertyChanged();
                    }
                }
            }

            public bool IsDescMore
            {
                get => _isDescMore;
                set
                {
                    if (_isDescMore != value)
                    {
                        _isDescMore = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string Description
            {
                get => _description;
                set
                {
                    if (_description != value)
                    {
                        _description = value;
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

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
   
}

