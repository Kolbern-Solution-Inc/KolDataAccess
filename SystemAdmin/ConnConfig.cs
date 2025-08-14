using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class ConnConfig : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _dbTypeID;
        private string _dbTypeCode;
        private string _dbTypeName;
        private string _dataConnectionTypeID;
        private string _dataConnTypeCode;
        private string _dataConnTypeName;
        private string _driver;
        private string _machineAddress;
        private string _port;
        private string _serverName;
        private string _dbName;
        private string _dbLogIn;
        private string _dbPassword;
        private string _url;
        private string _folderPath;
        private string _dsn;
        private bool _isRemoteServer;
        private bool _isApplicationDB;
        private string _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

        public string DBTypeID
        {
            get { return _dbTypeID; }
            set { _dbTypeID = value; OnPropertyChanged(nameof(DBTypeID)); }
        }

        public string DBTypeCode
        {
            get { return _dbTypeCode; }
            set { _dbTypeCode = value; OnPropertyChanged(nameof(DBTypeCode)); }
        }

        public string DBTypeName
        {
            get { return _dbTypeName; }
            set { _dbTypeName = value; OnPropertyChanged(nameof(DBTypeName)); }
        }

        public string DataConnectionTypeID
        {
            get { return _dataConnectionTypeID; }
            set { _dataConnectionTypeID = value; OnPropertyChanged(nameof(DataConnectionTypeID)); }
        }

        public string DataConnTypeCode
        {
            get { return _dataConnTypeCode; }
            set { _dataConnTypeCode = value; OnPropertyChanged(nameof(DataConnTypeCode)); }
        }

        public string DataConnTypeName
        {
            get { return _dataConnTypeName; }
            set { _dataConnTypeName = value; OnPropertyChanged(nameof(DataConnTypeName)); }
        }

        public string Driver
        {
            get { return _driver; }
            set { _driver = value; OnPropertyChanged(nameof(Driver)); }
        }

        public string MachineAddress
        {
            get { return _machineAddress; }
            set { _machineAddress = value; OnPropertyChanged(nameof(MachineAddress)); }
        }

        public string Port
        {
            get { return _port; }
            set { _port = value; OnPropertyChanged(nameof(Port)); }
        }

        public string ServerName
        {
            get { return _serverName; }
            set { _serverName = value; OnPropertyChanged(nameof(ServerName)); }
        }

        public string DBName
        {
            get { return _dbName; }
            set { _dbName = value; OnPropertyChanged(nameof(DBName)); }
        }

        public string DBLogIn
        {
            get { return _dbLogIn; }
            set { _dbLogIn = value; OnPropertyChanged(nameof(DBLogIn)); }
        }

        public string DBPassword
        {
            get { return _dbPassword; }
            set { _dbPassword = value; OnPropertyChanged(nameof(DBPassword)); }
        }

        public string URL
        {
            get { return _url; }
            set { _url = value; OnPropertyChanged(nameof(URL)); }
        }

        public string FolderPath
        {
            get { return _folderPath; }
            set { _folderPath = value; OnPropertyChanged(nameof(FolderPath)); }
        }

        public string DSN
        {
            get { return _dsn; }
            set { _dsn = value; OnPropertyChanged(nameof(DSN)); }
        }

        public bool IsRemoteServer
        {
            get { return _isRemoteServer; }
            set { _isRemoteServer = value; OnPropertyChanged(nameof(IsRemoteServer)); }
        }

        public bool IsApplicationDB
        {
            get { return _isApplicationDB; }
            set { _isApplicationDB = value; OnPropertyChanged(nameof(IsApplicationDB)); }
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