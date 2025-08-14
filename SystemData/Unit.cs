using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
    public class Unit : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string subjectOfMeasureID;
        private string subjectOfMeasureCode;
        private string subjectOfMeasureName;
        private bool isBase;
        private string baseUnitID;
        private string baseUnitCode;
        private string baseUnitName;
        private decimal multiplicationFactor;
        private bool isCounterType;
        private bool isIntervalType;
        private string description;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get { return id; }
            set
            {
                if (value != id)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get { return code; }
            set
            {
                if (value != code)
                {
                    code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (value != name)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string SubjectOfMeasureID
        {
            get { return subjectOfMeasureID; }
            set
            {
                if (value != subjectOfMeasureID)
                {
                    subjectOfMeasureID = value;
                    OnPropertyChanged(nameof(SubjectOfMeasureID));
                }
            }
        }

        public string SubjectOfMeasureCode
        {
            get { return subjectOfMeasureCode; }
            set
            {
                if (value != subjectOfMeasureCode)
                {
                    subjectOfMeasureCode = value;
                    OnPropertyChanged(nameof(SubjectOfMeasureCode));
                }
            }
        }

        public string SubjectOfMeasureName
        {
            get { return subjectOfMeasureName; }
            set
            {
                if (value != subjectOfMeasureName)
                {
                    subjectOfMeasureName = value;
                    OnPropertyChanged(nameof(SubjectOfMeasureName));
                }
            }
        }

        public bool IsBase
        {
            get { return isBase; }
            set
            {
                if (value != isBase)
                {
                    isBase = value;
                    OnPropertyChanged(nameof(IsBase));
                }
            }
        }

        public string BaseUnitID
        {
            get { return baseUnitID; }
            set
            {
                if (value != baseUnitID)
                {
                    baseUnitID = value;
                    OnPropertyChanged(nameof(BaseUnitID));
                }
            }
        }

        public string BaseUnitCode
        {
            get { return baseUnitCode; }
            set
            {
                if (value != baseUnitCode)
                {
                    baseUnitCode = value;
                    OnPropertyChanged(nameof(BaseUnitCode));
                }
            }
        }

        public string BaseUnitName
        {
            get { return baseUnitName; }
            set
            {
                if (value != baseUnitName)
                {
                    baseUnitName = value;
                    OnPropertyChanged(nameof(BaseUnitName));
                }
            }
        }

        public decimal MultiplicationFactor
        {
            get { return multiplicationFactor; }
            set
            {
                if (value != multiplicationFactor)
                {
                    multiplicationFactor = value;
                    OnPropertyChanged(nameof(MultiplicationFactor));
                }
            }
        }

        public bool IsCounterType
        {
            get { return isCounterType; }
            set
            {
                if (value != isCounterType)
                {
                    isCounterType = value;
                    OnPropertyChanged(nameof(IsCounterType));
                }
            }
        }

        public bool IsIntervalType
        {
            get { return isIntervalType; }
            set
            {
                if (value != isIntervalType)
                {
                    isIntervalType = value;
                    OnPropertyChanged(nameof(IsIntervalType));
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (value != description)
                {
                    description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
            set
            {
                if (value != deleteIndexer)
                {
                    deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

