using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemData
{
    using System.ComponentModel;

    
        public class DataType : INotifyPropertyChanged
        {
            private string _id;
            private string _type;
            private string _deleteIndexer;

            public string ID
            {
                get { return _id; }
                set { _id = value; NotifyPropertyChanged(); }
            }

            public string Type
            {
                get { return _type; }
                set { _type = value; NotifyPropertyChanged(); }
            }

            public string DeleteIndexer
            {
                get { return _deleteIndexer; }
                set { _deleteIndexer = value; NotifyPropertyChanged(); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
