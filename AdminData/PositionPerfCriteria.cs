using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class PositionPerfCriteria : INotifyPropertyChanged
    {
        private string _id;
        private string _positionID;
        private string _positionCode;
        private string _perfCriteriaGroupID;
        private string _perfCriteriaGroupCode;
        private string _perfCriteriaID;
        private string _perfCriteriaCode;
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

        public string PositionID
        {
            get => _positionID;
            set
            {
                if (_positionID != value)
                {
                    _positionID = value;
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

        public string PerfCriteriaGroupID
        {
            get => _perfCriteriaGroupID;
            set
            {
                if (_perfCriteriaGroupID != value)
                {
                    _perfCriteriaGroupID = value;
                    OnPropertyChanged(nameof(PerfCriteriaGroupID));
                }
            }
        }

        public string PerfCriteriaGroupCode
        {
            get => _perfCriteriaGroupCode;
            set
            {
                if (_perfCriteriaGroupCode != value)
                {
                    _perfCriteriaGroupCode = value;
                    OnPropertyChanged(nameof(PerfCriteriaGroupCode));
                }
            }
        }

        public string PerfCriteriaID
        {
            get => _perfCriteriaID;
            set
            {
                if (_perfCriteriaID != value)
                {
                    _perfCriteriaID = value;
                    OnPropertyChanged(nameof(PerfCriteriaID));
                }
            }
        }

        public string PerfCriteriaCode
        {
            get => _perfCriteriaCode;
            set
            {
                if (_perfCriteriaCode != value)
                {
                    _perfCriteriaCode = value;
                    OnPropertyChanged(nameof(PerfCriteriaCode));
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

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
