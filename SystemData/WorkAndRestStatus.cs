using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{
     public class WorkAndRestStatus : INotifyPropertyChanged
        {
            private string _id;
            private string _status;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set { _id = value; NotifyPropertyChanged(); }
            }

            public string Status
            {
                get { return _status; }
                set { _status = value; NotifyPropertyChanged(); }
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

