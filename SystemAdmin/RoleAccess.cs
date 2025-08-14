using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class RoleAccess : INotifyPropertyChanged
    {
        private string id;
        private string roleId;
        private string roleCode;
        private string accessUid;
        private string accessCode;
        private Guid deleteIndexer = Guid.Parse("00000000-0000-0000-0000-000000000000");

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string RoleID
        {
            get { return roleId; }
            set
            {
                if (roleId != value)
                {
                    roleId = value;
                    OnPropertyChanged(nameof(RoleID));
                }
            }
        }

        public string RoleCode
        {
            get { return roleCode; }
            set
            {
                if (roleCode != value)
                {
                    roleCode = value;
                    OnPropertyChanged(nameof(RoleCode));
                }
            }
        }

        public string AccessUID
        {
            get { return accessUid; }
            set
            {
                if (accessUid != value)
                {
                    accessUid = value;
                    OnPropertyChanged(nameof(AccessUID));
                }
            }
        }

        public string AccessCode
        {
            get { return accessCode; }
            set
            {
                if (accessCode != value)
                {
                    accessCode = value;
                    OnPropertyChanged(nameof(AccessCode));
                }
            }
        }

        public Guid DeleteIndexer
        {
            get { return deleteIndexer; }
            set
            {
                if (deleteIndexer != value)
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
