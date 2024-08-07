using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace KolbernMLA.KolDataAccess.SystemData
{
    

    public class ScheduleTypeValues : INotifyPropertyChanged
    {
        private string _id;
        private string _scheduleTypeID;
        private string _value;
        private Guid _deleteIndexer = Guid.Parse("00000000-0000-0000-0000-000000000000");

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string ScheduleTypeID
        {
            get => _scheduleTypeID;
            set => SetProperty(ref _scheduleTypeID, value);
        }

        public string Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        public Guid DeleteIndexer
        {
            get => _deleteIndexer;
            set => SetProperty(ref _deleteIndexer, value);
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
