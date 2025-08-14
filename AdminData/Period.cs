
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{

        public class Period : INotifyPropertyChanged
        {
            private string _id;
            private int? _code;
            private string _name;
            private DateTime _fromDate;
            private DateTime _toDate;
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

            public int? Code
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

            public DateTime FromDate
            {
                get { return _fromDate; }
                set
                {
                    _fromDate = value;
                    OnPropertyChanged(nameof(FromDate));
                }
            }

         
            public DateTime ToDate
            {
                get { return _toDate; }
                set
                {
                    _toDate = value;
                    OnPropertyChanged(nameof(ToDate));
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

