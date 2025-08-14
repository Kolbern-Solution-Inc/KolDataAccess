using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

        public class PersonShort : INotifyPropertyChanged
        {
            private string _id;
            private string _firstName;
            private string _lastName;
            private string _fullName;
            private string _rankID;
            private string _rankCode;
            private string _rankName;
            private string _siteCode;
            private string _siteName;
            private string _deptCode;
            private string _deptName;
            private string _positionID;
            private string _positionCode;
            private string _positionName;
            private string _nationalityCountryName;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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

            public string FullName
            {
                get => _fullName;
                set
                {
                    if (_fullName != value)
                    {
                        _fullName = value;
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

            public string SiteCode
            {
                get => _siteCode;
                set
                {
                    if (_siteCode != value)
                    {
                        _siteCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string SiteName
            {
                get => _siteName;
                set
                {
                    if (_siteName != value)
                    {
                        _siteName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string DeptCode
            {
                get => _deptCode;
                set
                {
                    if (_deptCode != value)
                    {
                        _deptCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string DeptName
            {
                get => _deptName;
                set
                {
                    if (_deptName != value)
                    {
                        _deptName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PositionID
            {
                get => _positionID;
                set
                {
                    if (_positionID != value)
                    {
                        _positionID = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PositionCode
            {
                get => _positionCode;
                set
                {
                    if (_positionCode != value)
                    {
                        _positionCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string PositionName
            {
                get => _positionName;
                set
                {
                    if (_positionName != value)
                    {
                        _positionName = value;
                        OnPropertyChanged();
                    }
                }
            }

            public string NationalityCountryName
            {
                get => _nationalityCountryName;
                set
                {
                    if (_nationalityCountryName != value)
                    {
                        _nationalityCountryName = value;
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
