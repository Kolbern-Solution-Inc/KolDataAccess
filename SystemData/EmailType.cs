using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class EmailType : INotifyPropertyChanged
    {
        private string id;
        private string name;
        private int positionNo;
        private bool isMngmtAlert;
        private decimal? interval;
        private string intervalTypeID;
        private string intervalTypeCode;
        private string intervalTypeName;
        private string moduleID;
        private string moduleCode;
        private string moduleName;
        private string objectTypeID;
        private string objectTypeCode;
        private string objectTypeName;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return id; }
            set { id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string Name
        {
            get { return name; }
            set { name = value; OnPropertyChanged(nameof(Name)); }
        }

        public int PositionNo
        {
            get { return positionNo; }
            set { positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public bool IsMngmtAlert
        {
            get { return isMngmtAlert; }
            set { isMngmtAlert = value; OnPropertyChanged(nameof(IsMngmtAlert)); }
        }

        public decimal? Interval
        {
            get { return interval; }
            set { interval = value; OnPropertyChanged(nameof(Interval)); }
        }

        public string IntervalTypeID
        {
            get { return intervalTypeID; }
            set { intervalTypeID = value; OnPropertyChanged(nameof(IntervalTypeID)); }
        }

        public string IntervalTypeCode
        {
            get { return intervalTypeCode; }
            set { intervalTypeCode = value; OnPropertyChanged(nameof(IntervalTypeCode)); }
        }

        public string IntervalTypeName
        {
            get { return intervalTypeName; }
            set { intervalTypeName = value; OnPropertyChanged(nameof(IntervalTypeName)); }
        }

        public string ModuleID
        {
            get { return moduleID; }
            set { moduleID = value; OnPropertyChanged(nameof(ModuleID)); }
        }

        public string ModuleCode
        {
            get { return moduleCode; }
            set { moduleCode = value; OnPropertyChanged(nameof(ModuleCode)); }
        }

        public string ModuleName
        {
            get { return moduleName; }
            set { moduleName = value; OnPropertyChanged(nameof(ModuleName)); }
        }

        public string ObjectTypeID
        {
            get { return objectTypeID; }
            set { objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
        }

        public string ObjectTypeCode
        {
            get { return objectTypeCode; }
            set { objectTypeCode = value; OnPropertyChanged(nameof(ObjectTypeCode)); }
        }

        public string ObjectTypeName
        {
            get { return objectTypeName; }
            set { objectTypeName = value; OnPropertyChanged(nameof(ObjectTypeName)); }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
            set { deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
