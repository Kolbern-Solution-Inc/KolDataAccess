using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
    public class MngmtAlertCriteria : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _moduleID;
        private string _moduleCode;
        private string _moduleName;
        private string _description;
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

        public string Code
        {
            get { return _code; }
            set
            {
                _code = value;
                OnPropertyChanged(nameof(Code));
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string ModuleID
        {
            get { return _moduleID; }
            set
            {
                _moduleID = value;
                OnPropertyChanged(nameof(ModuleID));
            }
        }

        public string ModuleCode
        {
            get { return _moduleCode; }
            set
            {
                _moduleCode = value;
                OnPropertyChanged(nameof(ModuleCode));
            }
        }

        public string ModuleName
        {
            get { return _moduleName; }
            set
            {
                _moduleName = value;
                OnPropertyChanged(nameof(ModuleName));
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged(nameof(Description));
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
