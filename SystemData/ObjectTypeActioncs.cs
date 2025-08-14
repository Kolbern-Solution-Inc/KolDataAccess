using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemData
{


    public class ObjectTypeAction : INotifyPropertyChanged
    {
        private string id;
        private string objectTypeId;
        private string objectTypeCode;
        private string objectTypeName;
        private string actionId;
        private string actionCode;
        private string actionName;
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

        public string ActionID
        {
            get { return actionId; }
            set
            {
                if (value != actionId)
                {
                    actionId = value;
                    OnPropertyChanged(nameof(ActionID));
                }
            }
        }

        public string ActionCode
        {
            get { return actionCode; }
            set
            {
                if (value != actionCode)
                {
                    actionCode = value;
                    OnPropertyChanged(nameof(ActionCode));
                }
            }
        }

        public string ActionName
        {
            get { return actionName; }
            set
            {
                if (value != actionName)
                {
                    actionName = value;
                    OnPropertyChanged(nameof(ActionName));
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