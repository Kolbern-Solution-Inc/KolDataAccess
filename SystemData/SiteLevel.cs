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
 public class SiteLevel : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private string _identifierID;
        private Guid _deleteIndexer = Guid.Parse("00000000-0000-0000-0000-000000000000");

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string IdentifierID
        {
            get => _identifierID;
            set => SetProperty(ref _identifierID, value);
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
