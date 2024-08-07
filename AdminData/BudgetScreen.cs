using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
   
    public class BudgetScreen : INotifyPropertyChanged
    {
        private string _id;
        private string _accountCode;
        private string _periodID1;
        private string _periodText1;
        private decimal? _value1;
        private decimal? _committed1;
        private decimal? _adjustment1;
        private string _adjustmentReason1;
        private string _periodID2;
        private string _periodText2;
        private decimal? _value2;
        private decimal? _committed2;
        private decimal? _adjustment2;
        private string _adjustmentReason2;
        private string _periodID3;
        private string _periodText3;
        private decimal? _value3;
        private decimal? _committed3;
        private decimal? _adjustment3;
        private string _adjustmentReason3;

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

        public string AccountCode
        {
            get { return _accountCode; }
            set
            {
                if (_accountCode != value)
                {
                    _accountCode = value;
                    OnPropertyChanged(nameof(AccountCode));
                }
            }
        }

        public string PeriodID1
        {
            get { return _periodID1; }
            set
            {
                if (_periodID1 != value)
                {
                    _periodID1 = value;
                    OnPropertyChanged(nameof(PeriodID1));
                }
            }
        }

        public string PeriodText1
        {
            get { return _periodText1; }
            set
            {
                if (_periodText1 != value)
                {
                    _periodText1 = value;
                    OnPropertyChanged(nameof(PeriodText1));
                }
            }
        }

        public decimal? Value1
        {
            get { return _value1; }
            set
            {
                if (_value1 != value)
                {
                    _value1 = value;
                    OnPropertyChanged(nameof(Value1));
                }
            }
        }

        public decimal? Committed1
        {
            get { return _committed1; }
            set
            {
                if (_committed1 != value)
                {
                    _committed1 = value;
                    OnPropertyChanged(nameof(Committed1));
                }
            }
        }

        public decimal? Adjustment1
        {
            get { return _adjustment1; }
            set
            {
                if (_adjustment1 != value)
                {
                    _adjustment1 = value;
                    OnPropertyChanged(nameof(Adjustment1));
                }
            }
        }

        public string AdjustmentReason1
        {
            get { return _adjustmentReason1; }
            set
            {
                if (_adjustmentReason1 != value)
                {
                    _adjustmentReason1 = value;
                    OnPropertyChanged(nameof(AdjustmentReason1));
                }
            }
        }

        public string PeriodID2
        {
            get { return _periodID2; }
            set
            {
                if (_periodID2 != value)
                {
                    _periodID2 = value;
                    OnPropertyChanged(nameof(PeriodID2));
                }
            }
        }

        public string PeriodText2
        {
            get { return _periodText2; }
            set
            {
                if (_periodText2 != value)
                {
                    _periodText2 = value;
                    OnPropertyChanged(nameof(PeriodText2));
                }
            }
        }

        public decimal? Value2
        {
            get { return _value2; }
            set
            {
                if (_value2 != value)
                {
                    _value2 = value;
                    OnPropertyChanged(nameof(Value2));
                }
            }
        }

        public decimal? Committed2
        {
            get { return _committed2; }
            set
            {
                if (_committed2 != value)
                {
                    _committed2 = value;
                    OnPropertyChanged(nameof(Committed2));
                }
            }
        }

        public decimal? Adjustment2
        {
            get { return _adjustment2; }
            set
            {
                if (_adjustment2 != value)
                {
                    _adjustment2 = value;
                    OnPropertyChanged(nameof(Adjustment2));
                }
            }
        }

        public string AdjustmentReason2
        {
            get { return _adjustmentReason2; }
            set
            {
                if (_adjustmentReason2 != value)
                {
                    _adjustmentReason2 = value;
                    OnPropertyChanged(nameof(AdjustmentReason2));
                }
            }
        }

        public string PeriodID3
        {
            get { return _periodID3; }
            set
            {
                if (_periodID3 != value)
                {
                    _periodID3 = value;
                    OnPropertyChanged(nameof(PeriodID3));
                }
            }
        }

        public string PeriodText3
        {
            get { return _periodText3; }
            set
            {
                if (_periodText3 != value)
                {
                    _periodText3 = value;
                    OnPropertyChanged(nameof(PeriodText3));
                }
            }
        }

        public decimal? Value3
        {
            get { return _value3; }
            set
            {
                if (_value3 != value)
                {
                    _value3 = value;
                    OnPropertyChanged(nameof(Value3));
                }
            }
        }

        public decimal? Committed3
        {
            get { return _committed3; }
            set
            {
                if (_committed3 != value)
                {
                    _committed3 = value;
                    OnPropertyChanged(nameof(Committed3));
                }
            }
        }

        public decimal? Adjustment3
        {
            get { return _adjustment3; }
            set
            {
                if (_adjustment3 != value)
                {
                    _adjustment3 = value;
                    OnPropertyChanged(nameof(Adjustment3));
                }
            }
        }

        public string AdjustmentReason3
        {
            get { return _adjustmentReason3; }
            set
            {
                if (_adjustmentReason3 != value)
                {
                    _adjustmentReason3 = value;
                    OnPropertyChanged(nameof(AdjustmentReason3));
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
