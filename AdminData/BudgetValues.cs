
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class BudgetValues : INotifyPropertyChanged
    {
        private string _id;
        private string _budgetPeriodId;
        private string _budgetId;
        private string _budgetCode;
        private string _budgetName;
        private string _periodId;
        private int? _periodCode;
        private string _periodName;
        private DateTime? _fromDate;
        private DateTime? _toDate;
        private string _siteAccountId;
        private string _siteId;
        private string _siteCode;
        private string _siteName;
        private string _accountId;
        private decimal? _value;
        private decimal? _adjustment;
        private string _adjustmentReason;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

        public string BudgetPeriodID
        {
            get => _budgetPeriodId;
            set
            {
                if (_budgetPeriodId != value)
                {
                    _budgetPeriodId = value;
                    OnPropertyChanged(nameof(BudgetPeriodID));
                }
            }
        }

        public string BudgetID
        {
            get => _budgetId;
            set
            {
                if (_budgetId != value)
                {
                    _budgetId = value;
                    OnPropertyChanged(nameof(BudgetID));
                }
            }
        }

        public string BudgetCode
        {
            get => _budgetCode;
            set
            {
                if (_budgetCode != value)
                {
                    _budgetCode = value;
                    OnPropertyChanged(nameof(BudgetCode));
                }
            }
        }

        public string BudgetName
        {
            get => _budgetName;
            set
            {
                if (_budgetName != value)
                {
                    _budgetName = value;
                    OnPropertyChanged(nameof(BudgetName));
                }
            }
        }

        public string PeriodID
        {
            get => _periodId;
            set
            {
                if (_periodId != value)
                {
                    _periodId = value;
                    OnPropertyChanged(nameof(PeriodID));
                }
            }
        }

        public int? PeriodCode
        {
            get => _periodCode;
            set
            {
                if (_periodCode != value)
                {
                    _periodCode = value;
                    OnPropertyChanged(nameof(PeriodCode));
                }
            }
        }

        public string PeriodName
        {
            get => _periodName;
            set
            {
                if (_periodName != value)
                {
                    _periodName = value;
                    OnPropertyChanged(nameof(PeriodName));
                }
            }
        }

        public DateTime? FromDate
        {
            get => _fromDate;
            set
            {
                if (_fromDate != value)
                {
                    _fromDate = value;
                    OnPropertyChanged(nameof(FromDate));
                }
            }
        }

        public DateTime? ToDate
        {
            get => _toDate;
            set
            {
                if (_toDate != value)
                {
                    _toDate = value;
                    OnPropertyChanged(nameof(ToDate));
                }
            }
        }

        public string SiteAccountID
        {
            get => _siteAccountId;
            set
            {
                if (_siteAccountId != value)
                {
                    _siteAccountId = value;
                    OnPropertyChanged(nameof(SiteAccountID));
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

        public string AccountID
        {
            get => _accountId;
            set
            {
                if (_accountId != value)
                {
                    _accountId = value;
                    OnPropertyChanged(nameof(AccountID));
                }
            }
        }

        public decimal? Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public decimal? Adjustment
        {
            get => _adjustment;
            set
            {
                if (_adjustment != value)
                {
                    _adjustment = value;
                    OnPropertyChanged(nameof(Adjustment));
                }
            }
        }

        public string AdjustmentReason
        {
            get => _adjustmentReason;
            set
            {
                if (_adjustmentReason != value)
                {
                    _adjustmentReason = value;
                    OnPropertyChanged(nameof(AdjustmentReason));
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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
