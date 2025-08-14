
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class LinkWindow : INotifyPropertyChanged
    {
        private string _id;
        private string _linkID;
        private string _linkName;
        private string _windowID;
        private string _windowCode;
        private string _windowName;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string LinkID
        {
            get { return _linkID; }
            set { _linkID = value; OnPropertyChanged(nameof(LinkID)); }
        }

        public string LinkName
        {
            get { return _linkName; }
            set { _linkName = value; OnPropertyChanged(nameof(LinkName)); }
        }

        public string WindowID
        {
            get { return _windowID; }
            set { _windowID = value; OnPropertyChanged(nameof(WindowID)); }
        }

        public string WindowCode
        {
            get { return _windowCode; }
            set { _windowCode = value; OnPropertyChanged(nameof(WindowCode)); }
        }

        public string WindowName
        {
            get { return _windowName; }
            set { _windowName = value; OnPropertyChanged(nameof(WindowName)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
