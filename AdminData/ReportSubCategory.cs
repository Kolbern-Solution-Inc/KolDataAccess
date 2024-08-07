using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.IO;

namespace KolbernMLA.KolDataAccess.AdminData
{

        public class ReportSubCategory : INotifyPropertyChanged
        {
            private string _id;
            private string _code;
            private string _name;
            private string _identifierId;
            private int _positionNo;
            private string _reportCategoryId;
            private string _reportCategoryCode;
            private string _reportCategoryName;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }

            [Required]
            [MaxLength(50)]
            public string ID
            {
                get => _id;
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        OnPropertyChanged();
                    }
                }
            }

            [Required]
            [MaxLength(50)]
            public string Code
            {
                get => _code;
                set
                {
                    if (_code != value)
                    {
                        _code = value;
                        OnPropertyChanged();
                    }
                }
            }

            [Required]
            [MaxLength(200)]
            public string Name
            {
                get => _name;
                set
                {
                    if (_name != value)
                    {
                        _name = value;
                        OnPropertyChanged();
                    }
                }
            }

            [MaxLength(50)]
            public string IdentifierID
            {
                get => _identifierId;
                set
                {
                    if (_identifierId != value)
                    {
                        _identifierId = value;
                        OnPropertyChanged();
                    }
                }
            }

            [Required]
            public int PositionNo
            {
                get => _positionNo;
                set
                {
                    if (_positionNo != value)
                    {
                        _positionNo = value;
                        OnPropertyChanged();
                    }
                }
            }

            [MaxLength(50)]
            public string ReportCategoryID
            {
                get => _reportCategoryId;
                set
                {
                    if (_reportCategoryId != value)
                    {
                        _reportCategoryId = value;
                        OnPropertyChanged();
                    }
                }
            }

            [MaxLength(50)]
            public string ReportCategoryCode
            {
                get => _reportCategoryCode;
                set
                {
                    if (_reportCategoryCode != value)
                    {
                        _reportCategoryCode = value;
                        OnPropertyChanged();
                    }
                }
            }

            [MaxLength(200)]
            public string ReportCategoryName
            {
                get => _reportCategoryName;
                set
                {
                    if (_reportCategoryName != value)
                    {
                        _reportCategoryName = value;
                        OnPropertyChanged();
                    }
                }
            }

            [MaxLength(int.MaxValue)]
            public string Description
            {
                get => _description;
                set
                {
                    if (_description != value)
                    {
                        _description = value;
                        OnPropertyChanged();
                    }
                }
            }

            [Required]
            [MaxLength(50)]
            public string DeleteIndexer
            {
                get => _deleteIndexer;
                set
                {
                    if (_deleteIndexer != value)
                    {
                        _deleteIndexer = value;
                        OnPropertyChanged();
                    }
                }
            }
        }
    }
