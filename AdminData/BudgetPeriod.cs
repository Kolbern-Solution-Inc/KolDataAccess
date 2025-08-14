
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class BudgetPeriod : INotifyPropertyChanged
        {
            private string _id;
            private string _budgetID;
            private string _budgetCode;
            private string _budgetName;
            private string _periodID;
            private int? _periodCode;
            private string _periodName;
            private DateTime _fromDate;
            private DateTime _toDate;
            private string _periodDescription;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }

            public string BudgetID
            {
                get { return _budgetID; }
                set
                {
                    _budgetID = value;
                    OnPropertyChanged(nameof(BudgetID));
                }
            }

            public string BudgetCode
            {
                get { return _budgetCode; }
                set
                {
                    _budgetCode = value;
                    OnPropertyChanged(nameof(BudgetCode));
                }
            }

            public string BudgetName
            {
                get { return _budgetName; }
                set
                {
                    _budgetName = value;
                    OnPropertyChanged(nameof(BudgetName));
                }
            }

            public string PeriodID
            {
                get { return _periodID; }
                set
                {
                    _periodID = value;
                    OnPropertyChanged(nameof(PeriodID));
                }
            }

            public int? PeriodCode
            {
                get { return _periodCode; }
                set
                {
                    _periodCode = value;
                    OnPropertyChanged(nameof(PeriodCode));
                }
            }

            public string PeriodName
            {
                get { return _periodName; }
                set
                {
                    _periodName = value;
                    OnPropertyChanged(nameof(PeriodName));
                }
            }

            public DateTime FromDate
            {
                get { return _fromDate; }
                set
                {
                    _fromDate = value;
                    OnPropertyChanged(nameof(FromDate));
                }
            }

            public DateTime ToDate
            {
                get { return _toDate; }
                set
                {
                    _toDate = value;
                    OnPropertyChanged(nameof(ToDate));
                }
            }

            public string PeriodDescription
            {
                get { return _periodDescription; }
                set
                {
                    _periodDescription = value;
                    OnPropertyChanged(nameof(PeriodDescription));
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

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


