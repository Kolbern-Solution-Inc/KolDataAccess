using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemData
{
 public class IntervalType : INotifyPropertyChanged
    {
        private string _iD;
        private string _code;
        private string? _name;
        private string _subjectOfMeasureID;
        private string _baseUnitID;
        private string _baseUnitCode;
        private string? _baseUnitName;
        private decimal _multiplicationFactor;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get => _iD;
            set => SetProperty(ref _iD, value);
        }
        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public string? Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string SubjectOfMeasureID
        {
            get => _subjectOfMeasureID;
            set => SetProperty(ref _subjectOfMeasureID, value);
        }

         public string BaseUnitID
          {
              get => _baseUnitID;
              set => SetProperty(ref _baseUnitID, value);
          }

          public string BaseUnitCode
          {
              get => _baseUnitCode;
              set => SetProperty(ref _baseUnitCode, value);
          }

        public string? BaseUnitName
        {
            get => _baseUnitName;
            set => SetProperty(ref _baseUnitName, value);
        }
       
        public decimal MultiplicationFactor
        {
            get => _multiplicationFactor;
            set => SetProperty(ref _multiplicationFactor, value);
        } 

        public string DeleteIndexer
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
