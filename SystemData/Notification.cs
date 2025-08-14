using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class Notification : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string objectTypeId;
        private string objectTypeCode;
        private string objectTypeName;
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

        public string ObjectTypeID
        {
            get { return objectTypeId; }
            set
            {
                if (value != objectTypeId)
                {
                    objectTypeId = value;
                    OnPropertyChanged(nameof(ObjectTypeID));
                }
            }
        }

        public string ObjectTypeCode
        {
            get { return objectTypeCode; }
            set
            {
                if (value != objectTypeCode)
                {
                    objectTypeCode = value;
                    OnPropertyChanged(nameof(ObjectTypeCode));
                }
            }
        }

        public string ObjectTypeName
        {
            get { return objectTypeName; }
            set
            {
                if (value != objectTypeName)
                {
                    objectTypeName = value;
                    OnPropertyChanged(nameof(ObjectTypeName));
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

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
