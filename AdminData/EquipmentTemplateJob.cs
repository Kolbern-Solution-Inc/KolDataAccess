using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class EquipmentTemplateJob : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _equipmentTemplateID;
        private string _equipmentTemplateCode;
        private string _equipmentTemplateName;
        private string _jobMasterID;
        private string _jobMasterCode;
        private string _intervalTypeID;
        private string _intervalTypeCode;
        private string _intervalTypeName;
        private decimal _interval;
        private string _altIntervalTypeID;
        private string _altIntervalTypeCode;
        private string _altIntervalTypeName;
        private decimal? _altInterval;
        private string _jobTypeID;
        private string _jobTypeCode;
        private string _jobTypeName;
        private string _responsibleID;
        private string _responsibleCode;
        private bool _hasDescChanged;
        private bool _isDescMore;
        private string _description;
        private int _deleteIndexer;
        private string _identifierID;
        private bool _attachmentExists;

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string EquipmentTemplateID
        {
            get { return _equipmentTemplateID; }
            set { _equipmentTemplateID = value; OnPropertyChanged(nameof(EquipmentTemplateID)); }
        }

        public string EquipmentTemplateCode
        {
            get { return _equipmentTemplateCode; }
            set { _equipmentTemplateCode = value; OnPropertyChanged(nameof(EquipmentTemplateCode)); }
        }

        public string EquipmentTemplateName
        {
            get { return _equipmentTemplateName; }
            set { _equipmentTemplateName = value; OnPropertyChanged(nameof(EquipmentTemplateName)); }
        }

        public string JobMasterID
        {
            get { return _jobMasterID; }
            set { _jobMasterID = value; OnPropertyChanged(nameof(JobMasterID)); }
        }

        public string JobMasterCode
        {
            get { return _jobMasterCode; }
            set { _jobMasterCode = value; OnPropertyChanged(nameof(JobMasterCode)); }
        }

        public string IntervalTypeID
        {
            get { return _intervalTypeID; }
            set { _intervalTypeID = value; OnPropertyChanged(nameof(IntervalTypeID)); }
        }

        public string IntervalTypeCode
        {
            get { return _intervalTypeCode; }
            set { _intervalTypeCode = value; OnPropertyChanged(nameof(IntervalTypeCode)); }
        }

        public string IntervalTypeName
        {
            get { return _intervalTypeName; }
            set { _intervalTypeName = value; OnPropertyChanged(nameof(IntervalTypeName)); }
        }

        public decimal Interval
        {
            get { return _interval; }
            set { _interval = value; OnPropertyChanged(nameof(Interval)); }
        }

        public string AltIntervalTypeID
        {
            get { return _altIntervalTypeID; }
            set { _altIntervalTypeID = value; OnPropertyChanged(nameof(AltIntervalTypeID)); }
        }

        public string AltIntervalTypeCode
        {
            get { return _altIntervalTypeCode; }
            set { _altIntervalTypeCode = value; OnPropertyChanged(nameof(AltIntervalTypeCode)); }
        }

        public string AltIntervalTypeName
        {
            get { return _altIntervalTypeName; }
            set { _altIntervalTypeName = value; OnPropertyChanged(nameof(AltIntervalTypeName)); }
        }

        public decimal? AltInterval
        {
            get { return _altInterval; }
            set { _altInterval = value; OnPropertyChanged(nameof(AltInterval)); }
        }

        public string JobTypeID
        {
            get { return _jobTypeID; }
            set { _jobTypeID = value; OnPropertyChanged(nameof(JobTypeID)); }
        }

        public string JobTypeCode
        {
            get { return _jobTypeCode; }
            set { _jobTypeCode = value; OnPropertyChanged(nameof(JobTypeCode)); }
        }

        public string JobTypeName
        {
            get { return _jobTypeName; }
            set { _jobTypeName = value; OnPropertyChanged(nameof(JobTypeName)); }
        }

        public string ResponsibleID
        {
            get { return _responsibleID; }
            set { _responsibleID = value; OnPropertyChanged(nameof(ResponsibleID)); }
        }

        public string ResponsibleCode
        {
            get { return _responsibleCode; }
            set { _responsibleCode = value; OnPropertyChanged(nameof(ResponsibleCode)); }
        }

        public bool HasDescChanged
        {
            get { return _hasDescChanged; }
            set { _hasDescChanged = value; OnPropertyChanged(nameof(HasDescChanged)); }
        }

        public bool IsDescMore
        {
            get { return _isDescMore; }
            set { _isDescMore = value; OnPropertyChanged(nameof(IsDescMore)); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public int DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public string IdentifierID
        {
            get { return _identifierID; }
            set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); }
        }

        public bool AttachmentExists
        {
            get { return _attachmentExists; }
            set { _attachmentExists = value; OnPropertyChanged(nameof(AttachmentExists)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
