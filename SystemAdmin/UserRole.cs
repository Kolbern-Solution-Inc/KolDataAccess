using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class UserRole : INotifyPropertyChanged
    {
        private string? roleID;
        private string? roleCode;

        public event PropertyChangedEventHandler PropertyChanged;

        public string? RoleID
        {
            get { return roleID; }
            set
            {
                if (roleID != value)
                {
                    roleID = value;
                    OnPropertyChanged(nameof(RoleID));
                }
            }
        }

        public string? RoleCode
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

        public UserRole()
        {
            RoleID = string.Empty;
            RoleCode = string.Empty;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
