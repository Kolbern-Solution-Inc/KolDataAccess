using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class NumberingTemplate : INotifyPropertyChanged
    {
        private string _id;
        private string _objectTypeID;
        private string _objectTypeCode;
        private string _objectTypeName;
        private string _object1;
        private string _object2;
        private string _object3;
        private string _object4;
        private string _template1;
        private string _template2;
        private string _template3;
        private string _template4;
        private string _separator;
        private string _digitsValue;
        private string _monthFormat;
        private string _yearFormat;
        private bool _resetAtMonth;
        private bool _resetAtYear;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeID; }
            set { _objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
        }

        public string ObjectTypeCode
        {
            get { return _objectTypeCode; }
            set { _objectTypeCode = value; OnPropertyChanged(nameof(ObjectTypeCode)); }
        }

        public string ObjectTypeName
        {
            get { return _objectTypeName; }
            set { _objectTypeName = value; OnPropertyChanged(nameof(ObjectTypeName)); }
        }

        public string Object1
        {
            get { return _object1; }
            set { _object1 = value; OnPropertyChanged(nameof(Object1)); }
        }

        public string Object2
        {
            get { return _object2; }
            set { _object2 = value; OnPropertyChanged(nameof(Object2)); }
        }

        public string Object3
        {
            get { return _object3; }
            set { _object3 = value; OnPropertyChanged(nameof(Object3)); }
        }

        public string Object4
        {
            get { return _object4; }
            set { _object4 = value; OnPropertyChanged(nameof(Object4)); }
        }

        public string Template1
        {
            get { return _template1; }
            set { _template1 = value; OnPropertyChanged(nameof(Template1)); }
        }

        public string Template2
        {
            get { return _template2; }
            set { _template2 = value; OnPropertyChanged(nameof(Template2)); }
        }

        public string Template3
        {
            get { return _template3; }
            set { _template3 = value; OnPropertyChanged(nameof(Template3)); }
        }

        public string Template4
        {
            get { return _template4; }
            set { _template4 = value; OnPropertyChanged(nameof(Template4)); }
        }

        public string Separator
        {
            get { return _separator; }
            set { _separator = value; OnPropertyChanged(nameof(Separator)); }
        }

        public string DigitsValue
        {
            get { return _digitsValue; }
            set { _digitsValue = value; OnPropertyChanged(nameof(DigitsValue)); }
        }

        public string MonthFormat
        {
            get { return _monthFormat; }
            set { _monthFormat = value; OnPropertyChanged(nameof(MonthFormat)); }
        }

        public string YearFormat
        {
            get { return _yearFormat; }
            set { _yearFormat = value; OnPropertyChanged(nameof(YearFormat)); }
        }

        public bool ResetAtMonth
        {
            get { return _resetAtMonth; }
            set { _resetAtMonth = value; OnPropertyChanged(nameof(ResetAtMonth)); }
        }

        public bool ResetAtYear
        {
            get { return _resetAtYear; }
            set { _resetAtYear = value; OnPropertyChanged(nameof(ResetAtYear)); }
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
