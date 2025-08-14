using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
   
    public class PerformanceEvaluationOccasion : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private bool hasDescChanged;
        private bool isDescMore;
        private string description;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string Code
        {
            get => code;
            set
            {
                if (code != value)
                {
                    code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public bool HasDescChanged
        {
            get => hasDescChanged;
            set
            {
                if (hasDescChanged != value)
                {
                    hasDescChanged = value;
                    OnPropertyChanged(nameof(HasDescChanged));
                }
            }
        }

        public bool IsDescMore
        {
            get => isDescMore;
            set
            {
                if (isDescMore != value)
                {
                    isDescMore = value;
                    OnPropertyChanged(nameof(IsDescMore));
                }
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (description != value)
                {
                    description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string DeleteIndexer
        {
            get => deleteIndexer;
            set
            {
                if (deleteIndexer != value)
                {
                    deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
