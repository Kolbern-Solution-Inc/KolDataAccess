using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class Regulation : INotifyPropertyChanged
    {
        private string _id;
        private string _name;
        private string _regulationSubCategoryID;
        private int _positionNo;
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

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string RegulationSubCategoryID
        {
            get { return _regulationSubCategoryID; }
            set
            {
                _regulationSubCategoryID = value;
                OnPropertyChanged(nameof(RegulationSubCategoryID));
            }
        }

        public int PositionNo
        {
            get { return _positionNo; }
            set
            {
                _positionNo = value;
                OnPropertyChanged(nameof(PositionNo));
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