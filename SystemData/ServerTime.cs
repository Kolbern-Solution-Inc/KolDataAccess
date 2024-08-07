using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemData
{
   
    public class ServerTime : INotifyPropertyChanged
    {
        private DateTime? _serverTime;

        public DateTime? ServerTimeValue
        {
            get => _serverTime;
            set
            {
                if (_serverTime != value)
                {
                    _serverTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    

}
