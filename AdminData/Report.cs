using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
  public class Report : INotifyPropertyChanged
    {
        private string? _id;
        private string _name;
        private string _reportID;
        private string? _identifierID;
        private string? _iconCode;
        private string _positionNo;
        private string _reportTypeID;
        private string _reportTypeCode;
        private string? _reportTypeName;
        private string? _reportSubCategoryID;
        private string? _reportSubCategoryCode;
        private string? _reportSubCategoryName;
        private string? _reportCategoryCode;
        private string? _reportCategoryName;
        private string? _reportGroupID;
        private string? _reportGroupCode;
        private string? _reportGroupName;
        private string? _connConfigID;
        private string? _connConfigCode;
        private string? _connConfigName;
        private bool _isSystemReport;
        private string? _description;
        private decimal? _version;
        private DateTime? _revisionDate;
        private string _statusID;
        private string _statusCode;
        private string? _statusName;
        private string? _revisionDescription;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string? ID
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

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string ReportID
        {
            get => _reportID;
            set
            {
                if (_reportID != value)
                {
                    _reportID = value;
                    OnPropertyChanged(nameof(ReportID));
                }
            }
        }

        public string? IdentifierID
        {
            get => _identifierID;
            set
            {
                if (_identifierID != value)
                {
                    _identifierID = value;
                    OnPropertyChanged(nameof(IdentifierID));
                }
            }
        }

        public string? IconCode
        {
            get => _iconCode;
            set
            {
                if (_iconCode != value)
                {
                    _iconCode = value;
                    OnPropertyChanged(nameof(IconCode));
                }
            }
        }

        public string PositionNo
        {
            get => _positionNo;
            set
            {
                if (_positionNo != value)
                {
                    _positionNo = value;
                    OnPropertyChanged(nameof(PositionNo));
                }
            }
        }

        public string ReportTypeID
        {
            get => _reportTypeID;
            set
            {
                if (_reportTypeID != value)
                {
                    _reportTypeID = value;
                    OnPropertyChanged(nameof(ReportTypeID));
                }
            }
        }

        public string ReportTypeCode
        {
            get => _reportTypeCode;
            set
            {
                if (_reportTypeCode != value)
                {
                    _reportTypeCode = value;
                    OnPropertyChanged(nameof(ReportTypeCode));
                }
            }
        }

        public string? ReportTypeName
        {
            get => _reportTypeName;
            set
            {
                if (_reportTypeName != value)
                {
                    _reportTypeName = value;
                    OnPropertyChanged(nameof(ReportTypeName));
                }
            }
        }

        public string? ReportSubCategoryID
        {
            get => _reportSubCategoryID;
            set
            {
                if (_reportSubCategoryID != value)
                {
                    _reportSubCategoryID = value;
                    OnPropertyChanged(nameof(ReportSubCategoryID));
                }
            }
        }

        public string? ReportSubCategoryCode
        {
            get => _reportSubCategoryCode;
            set
            {
                if (_reportSubCategoryCode != value)
                {
                    _reportSubCategoryCode = value;
                    OnPropertyChanged(nameof(ReportSubCategoryCode));
                }
            }
        }

        public string? ReportSubCategoryName
        {
            get => _reportSubCategoryName;
            set
            {
                if (_reportSubCategoryName != value)
                {
                    _reportSubCategoryName = value;
                    OnPropertyChanged(nameof(ReportSubCategoryName));
                }
            }
        }

        public string? ReportCategoryCode
        {
            get => _reportCategoryCode;
            set
            {
                if (_reportCategoryCode != value)
                {
                    _reportCategoryCode = value;
                    OnPropertyChanged(nameof(ReportCategoryCode));
                }
            }
        }

        public string? ReportCategoryName
        {
            get => _reportCategoryName;
            set
            {
                if (_reportCategoryName != value)
                {
                    _reportCategoryName = value;
                    OnPropertyChanged(nameof(ReportCategoryName));
                }
            }
        }

        public string? ReportGroupID
        {
            get => _reportGroupID;
            set
            {
                if (_reportGroupID != value)
                {
                    _reportGroupID = value;
                    OnPropertyChanged(nameof(ReportGroupID));
                }
            }
        }

        public string? ReportGroupCode
        {
            get => _reportGroupCode;
            set
            {
                if (_reportGroupCode != value)
                {
                    _reportGroupCode = value;
                    OnPropertyChanged(nameof(ReportGroupCode));
                }
            }
        }

        public string? ReportGroupName
        {
            get => _reportGroupName;
            set
            {
                if (_reportGroupName != value)
                {
                    _reportGroupName = value;
                    OnPropertyChanged(nameof(ReportGroupName));
                }
            }
        }

        public string? ConnConfigID
        {
            get => _connConfigID;
            set
            {
                if (_connConfigID != value)
                {
                    _connConfigID = value;
                    OnPropertyChanged(nameof(ConnConfigID));
                }
            }
        }

        public string? ConnConfigCode
        {
            get => _connConfigCode;
            set
            {
                if (_connConfigCode != value)
                {
                    _connConfigCode = value;
                    OnPropertyChanged(nameof(ConnConfigCode));
                }
            }
        }

        public string? ConnConfigName
        {
            get => _connConfigName;
            set
            {
                if (_connConfigName != value)
                {
                    _connConfigName = value;
                    OnPropertyChanged(nameof(ConnConfigName));
                }
            }
        }

        public bool IsSystemReport
        {
            get => _isSystemReport;
            set
            {
                if (_isSystemReport != value)
                {
                    _isSystemReport = value;
                    OnPropertyChanged(nameof(IsSystemReport));
                }
            }
        }

        public string? Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public decimal? Version
        {
            get => _version;
            set
            {
                if (_version != value)
                {
                    _version = value;
                    OnPropertyChanged(nameof(Version));
                }
            }
        }

        public DateTime? RevisionDate
        {
            get => _revisionDate;
            set
            {
                if (_revisionDate != value)
                {
                    _revisionDate = value;
                    OnPropertyChanged(nameof(RevisionDate));
                }
            }
        }

        public string StatusID
        {
            get => _statusID;
            set
            {
                if (_statusID != value)
                {
                    _statusID = value;
                    OnPropertyChanged(nameof(StatusID));
                }
            }
        }

        public string StatusCode
        {
            get => _statusCode;
            set
            {
                if (_statusCode != value)
                {
                    _statusCode = value;
                    OnPropertyChanged(nameof(StatusCode));
                }
            }
        }

        public string? StatusName
        {
            get => _statusName;
            set
            {
                if (_statusName != value)
                {
                    _statusName = value;
                    OnPropertyChanged(nameof(StatusName));
                }
            }
        }

        public string? RevisionDescription
        {
            get => _revisionDescription;
            set
            {
                if (_revisionDescription != value)
                {
                    _revisionDescription = value;
                    OnPropertyChanged(nameof(RevisionDescription));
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
