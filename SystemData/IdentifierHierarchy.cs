using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace KolbernMLA.KolDataAccess.SystemData
{
   

    public class IdentifierHierarchy : INotifyPropertyChanged
    {
        private string _id;
        private string _identifierID;
        private string _identifierCode;
        private string _parentID;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        [Key]
        [StringLength(50)]
        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        [StringLength(50)]
        public string IdentifierID
        {
            get => _identifierID;
            set
            {
                if (_identifierID != value)
                {
                    _identifierID = value;
                    OnPropertyChanged(nameof(IdentifierID));
                }
            }
        }

        [StringLength(50)]
        public string IdentifierCode
        {
            get => _identifierCode;
            set
            {
                if (_identifierCode != value)
                {
                    _identifierCode = value;
                    OnPropertyChanged(nameof(IdentifierCode));
                }
            }
        }

        [StringLength(50)]
        public string ParentID
        {
            get => _parentID;
            set
            {
                if (_parentID != value)
                {
                    _parentID = value;
                    OnPropertyChanged(nameof(ParentID));
                }
            }
        }

        [StringLength(50)]
        public string DeleteIndexer
        {
            get => _deleteIndexer;
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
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
