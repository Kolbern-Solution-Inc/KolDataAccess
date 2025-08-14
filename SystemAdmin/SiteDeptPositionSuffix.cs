using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  
        public class SiteDeptPositionSuffix : INotifyPropertyChanged
        {
            private string _id;
            private string _siteDeptPositionId;
            private string _suffixId;
            private string _siteId;
            private string _siteCode;
            private string _siteName;
            private string _principalId;
            private string _principalCode;
            private string _principalName;
            private string _ownerId;
            private string _ownerCode;
            private string _ownerName;
            private string _deptId;
            private string _deptCode;
            private string _deptName;
            private string _positionId;
            private string _positionCode;
            private string _positionName;
            private string _suffixCode;
            private bool? _isActive;
            private bool? _isPrefix;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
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
                        OnPropertyChanged(nameof(ID));
                    }
                }
            }

            public string SiteDeptPositionID
            {
                get => _siteDeptPositionId;
                set
                {
                    if (_siteDeptPositionId != value)
                    {
                        _siteDeptPositionId = value;
                        OnPropertyChanged(nameof(SiteDeptPositionID));
                    }
                }
            }

            public string SuffixID
            {
                get => _suffixId;
                set
                {
                    if (_suffixId != value)
                    {
                        _suffixId = value;
                        OnPropertyChanged(nameof(SuffixID));
                    }
                }
            }

            public string SiteID
            {
                get => _siteId;
                set
                {
                    if (_siteId != value)
                    {
                        _siteId = value;
                        OnPropertyChanged(nameof(SiteID));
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
                        OnPropertyChanged(nameof(SiteCode));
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
                        OnPropertyChanged(nameof(SiteName));
                    }
                }
            }

            public string PrincipalID
            {
                get => _principalId;
                set
                {
                    if (_principalId != value)
                    {
                        _principalId = value;
                        OnPropertyChanged(nameof(PrincipalID));
                    }
                }
            }

            public string PrincipalCode
            {
                get => _principalCode;
                set
                {
                    if (_principalCode != value)
                    {
                        _principalCode = value;
                        OnPropertyChanged(nameof(PrincipalCode));
                    }
                }
            }

            public string PrincipalName
            {
                get => _principalName;
                set
                {
                    if (_principalName != value)
                    {
                        _principalName = value;
                        OnPropertyChanged(nameof(PrincipalName));
                    }
                }
            }

            public string OwnerID
            {
                get => _ownerId;
                set
                {
                    if (_ownerId != value)
                    {
                        _ownerId = value;
                        OnPropertyChanged(nameof(OwnerID));
                    }
                }
            }

            public string OwnerCode
            {
                get => _ownerCode;
                set
                {
                    if (_ownerCode != value)
                    {
                        _ownerCode = value;
                        OnPropertyChanged(nameof(OwnerCode));
                    }
                }
            }

            public string OwnerName
            {
                get => _ownerName;
                set
                {
                    if (_ownerName != value)
                    {
                        _ownerName = value;
                        OnPropertyChanged(nameof(OwnerName));
                    }
                }
            }

            public string DeptID
            {
                get => _deptId;
                set
                {
                    if (_deptId != value)
                    {
                        _deptId = value;
                        OnPropertyChanged(nameof(DeptID));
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
                        OnPropertyChanged(nameof(DeptCode));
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
                        OnPropertyChanged(nameof(DeptName));
                    }
                }
            }

            public string PositionID
            {
                get => _positionId;
                set
                {
                    if (_positionId != value)
                    {
                        _positionId = value;
                        OnPropertyChanged(nameof(PositionID));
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
                        OnPropertyChanged(nameof(PositionCode));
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
                        OnPropertyChanged(nameof(PositionName));
                    }
                }
            }

            public string SuffixCode
            {
                get => _suffixCode;
                set
                {
                    if (_suffixCode != value)
                    {
                        _suffixCode = value;
                        OnPropertyChanged(nameof(SuffixCode));
                    }
                }
            }

            public bool? IsActive
            {
                get => _isActive;
                set
                {
                    if (_isActive != value)
                    {
                        _isActive = value;
                        OnPropertyChanged(nameof(IsActive));
                    }
                }
            }

            public bool? IsPrefix
            {
                get => _isPrefix;
                set
                {
                    if (_isPrefix != value)
                    {
                        _isPrefix = value;
                        OnPropertyChanged(nameof(IsPrefix));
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
                        OnPropertyChanged(nameof(DeleteIndexer));
                    }
                }
            }
        }
    }

