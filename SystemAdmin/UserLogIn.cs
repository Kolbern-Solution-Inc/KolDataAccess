using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class UserLogIn : INotifyPropertyChanged
    {
        private string id;
        private string? logIn;
        private string? password;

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

        public string? LogIn
        {
            get { return logIn; }
            set
            {
                if (logIn != value)
                {
                    logIn = value;
                    OnPropertyChanged(nameof(LogIn));
                }
            }
        }

        public string? Password
        {
            get { return password; }
            set
            {
                if (password != value)
                {
                    password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

        public UserLogIn()
        {
            ID = string.Empty;
            LogIn = string.Empty;
            Password = string.Empty;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
