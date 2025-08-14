using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemData
{

    public class UnitBase : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string subjectOfMeasureID;
        private string subjectOfMeasureCode;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        public string ID
        {
            get { return id; }
            set
            {
                if (value != id)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get { return code; }
            set
            {
                if (value != code)
                {
                    code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (value != name)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string SubjectOfMeasureID
        {
            get { return subjectOfMeasureID; }
            set
            {
                if (value != subjectOfMeasureID)
                {
                    subjectOfMeasureID = value;
                    OnPropertyChanged(nameof(SubjectOfMeasureID));
                }
            }
        }

        public string SubjectOfMeasureCode
        {
            get { return subjectOfMeasureCode; }
            set
            {
                if (value != subjectOfMeasureCode)
                {
                    subjectOfMeasureCode = value;
                    OnPropertyChanged(nameof(SubjectOfMeasureCode));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
            set
            {
                if (value != deleteIndexer)
                {
                    deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
   
}
