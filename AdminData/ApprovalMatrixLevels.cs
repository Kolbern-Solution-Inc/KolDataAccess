
using System;
using System.ComponentModel;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class ApprovalMatrixLevel : INotifyPropertyChanged
        {
            private string _id;
            private string _approvalMatrixID;
            private string _objectTypeID;
            private string _approvalMatrixName;
            private string _objectTypeName;
            private int? _level;
            private decimal? _monetaryLimit;
            private string _monetaryLimitCurrencyID;
            private string _monetaryLimitCurrencyCode;
            private string _monetaryLimitCurrencyName;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set { _id = value; OnPropertyChanged(nameof(ID)); }
            }

            public string ApprovalMatrixID
            {
                get { return _approvalMatrixID; }
                set { _approvalMatrixID = value; OnPropertyChanged(nameof(ApprovalMatrixID)); }
            }

            public string ObjectTypeID
            {
                get { return _objectTypeID; }
                set { _objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
            }

            public string ApprovalMatrixName
            {
                get { return _approvalMatrixName; }
                set { _approvalMatrixName = value; OnPropertyChanged(nameof(ApprovalMatrixName)); }
            }

            public string ObjectTypeName
            {
                get { return _objectTypeName; }
                set { _objectTypeName = value; OnPropertyChanged(nameof(ObjectTypeName)); }
            }

            public int? Level
            {
                get { return _level; }
                set { _level = value; OnPropertyChanged(nameof(Level)); }
            }

            public decimal? MonetaryLimit
            {
                get { return _monetaryLimit; }
                set { _monetaryLimit = value; OnPropertyChanged(nameof(MonetaryLimit)); }
            }

            public string MonetaryLimitCurrencyID
            {
                get { return _monetaryLimitCurrencyID; }
                set { _monetaryLimitCurrencyID = value; OnPropertyChanged(nameof(MonetaryLimitCurrencyID)); }
            }

            public string MonetaryLimitCurrencyCode
            {
                get { return _monetaryLimitCurrencyCode; }
                set { _monetaryLimitCurrencyCode = value; OnPropertyChanged(nameof(MonetaryLimitCurrencyCode)); }
            }

            public string MonetaryLimitCurrencyName
            {
                get { return _monetaryLimitCurrencyName; }
                set { _monetaryLimitCurrencyName = value; OnPropertyChanged(nameof(MonetaryLimitCurrencyName)); }
            }

            public string Description
            {
                get { return _description; }
                set { _description = value; OnPropertyChanged(nameof(Description)); }
            }

            public string DeleteIndexer
            {
                get { return _deleteIndexer; }
                set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


