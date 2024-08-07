using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace KolbernMLA.KolDataAccess.SystemData
{
  
 
        public class Identifier : INotifyPropertyChanged
        {
            private string _id;
            private string _code;
            private string? _name;
            private string? _iconId;
            private string? _iconCode;
            private string? _description;
            private string? _deleteIndexer = "00000000-0000-0000-0000-000000000000";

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

            [Required]
            [StringLength(50)]
            public string Code
            {
                get => _code;
                set
                {
                    if (_code != value)
                    {
                        _code = value;
                        OnPropertyChanged(nameof(Code));
                    }
                }
            }

            [StringLength(50)]
            public string? Name
            {
                get => _name;
                set
                {
                    if (_name != value)
                    {
                        _name = value;
                        OnPropertyChanged(nameof(Name));
                    }
                }
            }

            [StringLength(50)]
            public string? IconID
            {
                get => _iconId;
                set
                {
                    if (_iconId != value)
                    {
                        _iconId = value;
                        OnPropertyChanged(nameof(IconID));
                    }
                }
            }

            [StringLength(50)]
            public string? IconCode
            {
                get => _iconCode;
                set
                {
                    if (_iconCode != value)
                    {
                        _iconCode = value;
                        OnPropertyChanged(nameof(IconCode));
                    }
                }
            }

            [StringLength(int.MaxValue)]
            public string? Description
            {
                get => _description;
                set
                {
                    if (_description != value)
                    {
                        _description = value;
                        OnPropertyChanged(nameof(Description));
                    }
                }
            }

            [StringLength(50)]
            public string? DeleteIndexer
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

