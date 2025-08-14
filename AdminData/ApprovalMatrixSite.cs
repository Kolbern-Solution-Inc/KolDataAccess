using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class ApprovalMatrixSite : INotifyPropertyChanged
        {
            private string _id;
            private string _approvalMatrixID;
            private string _approvalMatrixName;
            private string _siteID;
            private string _siteCode;
            private string _siteName;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

            public string ApprovalMatrixID
            {
                get { return _approvalMatrixID; }
                set
                {
                    if (_approvalMatrixID != value)
                    {
                        _approvalMatrixID = value;
                        NotifyPropertyChanged(nameof(ApprovalMatrixID));
                    }
                }
            }

            public string ApprovalMatrixName
            {
                get { return _approvalMatrixName; }
                set
                {
                    if (_approvalMatrixName != value)
                    {
                        _approvalMatrixName = value;
                        NotifyPropertyChanged(nameof(ApprovalMatrixName));
                    }
                }
            }

            public string SiteID
            {
                get { return _siteID; }
                set
                {
                    if (_siteID != value)
                    {
                        _siteID = value;
                        NotifyPropertyChanged(nameof(SiteID));
                    }
                }
            }

            public string SiteCode
            {
                get { return _siteCode; }
                set
                {
                    if (_siteCode != value)
                    {
                        _siteCode = value;
                        NotifyPropertyChanged(nameof(SiteCode));
                    }
                }
            }

            public string SiteName
            {
                get { return _siteName; }
                set
                {
                    if (_siteName != value)
                    {
                        _siteName = value;
                        NotifyPropertyChanged(nameof(SiteName));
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

            public event PropertyChangedEventHandler PropertyChanged;

            private void NotifyPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

