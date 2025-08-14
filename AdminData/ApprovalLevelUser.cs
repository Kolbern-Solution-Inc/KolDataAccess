
using System;
using System.ComponentModel;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class ApprovalLevelUser : INotifyPropertyChanged
    {
        private string _id;
        private string _approvalMatrixLevelId;
        private string _approvalMatrixId;
        private string _objectTypeId;
        private int _levl;
        private string _positionId;
        private string _positionCode;
        private string _positionName;
        private string _userId1;
        private string _firstName;
        private string _middleName;
        private string _lastName;
        private string _backupPositionId;
        private string _backupPositionCode;
        private string _backupPositionName;
        private string _backupUserId;
        private string _backupFirstName;
        private string _backupMiddleName;
        private string _backupLastName;
        private string _approvalMatrixName;
        private int _escalationDays;
        private decimal _monetaryLimit;
        private string _monetaryLimitCurrencyId;
        private string _monetaryLimitCurrencyCode;
        private string _monetaryLimitCurrencyName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string ApprovalMatrixLevelID
        {
            get { return _approvalMatrixLevelId; }
            set { _approvalMatrixLevelId = value; OnPropertyChanged(nameof(ApprovalMatrixLevelID)); }
        }

        public string ApprovalMatrixID
        {
            get { return _approvalMatrixId; }
            set { _approvalMatrixId = value; OnPropertyChanged(nameof(ApprovalMatrixID)); }
        }

        public string ObjectTypeID
        {
            get { return _objectTypeId; }
            set { _objectTypeId = value; OnPropertyChanged(nameof(ObjectTypeID)); }
        }

        public int Levl
        {
            get { return _levl; }
            set { _levl = value; OnPropertyChanged(nameof(Levl)); }
        }

        public string PositionID
        {
            get { return _positionId; }
            set { _positionId = value; OnPropertyChanged(nameof(PositionID)); }
        }

        public string PositionCode
        {
            get { return _positionCode; }
            set { _positionCode = value; OnPropertyChanged(nameof(PositionCode)); }
        }

        public string PositionName
        {
            get { return _positionName; }
            set { _positionName = value; OnPropertyChanged(nameof(PositionName)); }
        }

        public string UserID1
        {
            get { return _userId1; }
            set { _userId1 = value; OnPropertyChanged(nameof(UserID1)); }
        }

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string MiddleName
        {
            get { return _middleName; }
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string BackupPositionID
        {
            get { return _backupPositionId; }
            set { _backupPositionId = value; OnPropertyChanged(nameof(BackupPositionID)); }
        }

        public string BackupPositionCode
        {
            get { return _backupPositionCode; }
            set { _backupPositionCode = value; OnPropertyChanged(nameof(BackupPositionCode)); }
        }

        public string BackupPositionName
        {
            get { return _backupPositionName; }
            set { _backupPositionName = value; OnPropertyChanged(nameof(BackupPositionName)); }
        }

        public string BackupUserID
        {
            get { return _backupUserId; }
            set { _backupUserId = value; OnPropertyChanged(nameof(BackupUserID)); }
        }

        public string BackupFirstName
        {
            get { return _backupFirstName; }
            set { _backupFirstName = value; OnPropertyChanged(nameof(BackupFirstName)); }
        }

        public string BackupMiddleName
        {
            get { return _backupMiddleName; }
            set { _backupMiddleName = value; OnPropertyChanged(nameof(BackupMiddleName)); }
        }

        public string BackupLastName
        {
            get { return _backupLastName; }
            set { _backupLastName = value; OnPropertyChanged(nameof(BackupLastName)); }
        }

        public string ApprovalMatrixName
        {
            get { return _approvalMatrixName; }
            set { _approvalMatrixName = value; OnPropertyChanged(nameof(ApprovalMatrixName)); }
        }

        public int EscalationDays
        {
            get { return _escalationDays; }
            set { _escalationDays = value; OnPropertyChanged(nameof(EscalationDays)); }
        }

        public decimal MonetaryLimit
        {
            get { return _monetaryLimit; }
            set { _monetaryLimit = value; OnPropertyChanged(nameof(MonetaryLimit)); }
        }

        public string MonetaryLimitCurrencyID
        {
            get { return _monetaryLimitCurrencyId; }
            set { _monetaryLimitCurrencyId = value; OnPropertyChanged(nameof(MonetaryLimitCurrencyID)); }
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
