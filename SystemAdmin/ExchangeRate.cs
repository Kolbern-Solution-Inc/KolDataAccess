using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

        public class ExchangeRate : INotifyPropertyChanged
        {
            private string id;
            private string sourceCurrencyID;
            private string targetCurrencyID;
            private string sourceCurrencyCode;
            private string sourceCurrencyName;
            private string targetCurrencyCode;
            private string targetCurrencyName;
            private decimal rate = 1;
            private DateTime fromDateTime;
            private DateTime? toDateTime;
            private bool? attachmentExists = false;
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
                        OnPropertyChanged("ID");
                    }
                }
            }


            public string SourceCurrencyID
            {
                get => sourceCurrencyID;
                set
                {
                    if (sourceCurrencyID != value)
                    {
                        sourceCurrencyID = value;
                        OnPropertyChanged("SourceCurrencyID");
                    }
                }
            }


            public string TargetCurrencyID
        {
            get => targetCurrencyID;
            set
            {
                if (targetCurrencyID != value)
                {
                    targetCurrencyID = value;
                    OnPropertyChanged("TargetCurrencyID");
                }
            }

        }
            public string SourceCurrencyCode
        {
            get => sourceCurrencyCode;
            set
            {
                if (sourceCurrencyCode != value)
                {
                    sourceCurrencyCode = value;
                    OnPropertyChanged("SourceCurrencyCode");
                }
            }
        }
            public string SourceCurrencyName
            {
                get => sourceCurrencyName;
                set
                {
                    if (sourceCurrencyName != value)
                    {
                        sourceCurrencyName = value;
                        OnPropertyChanged("SourceCurrencyName");
                    }
                }
            }

            public string TargetCurrencyCode
            {
                get => targetCurrencyCode;
                set
                {
                    if (targetCurrencyCode != value)
                    {
                        targetCurrencyCode = value;
                        OnPropertyChanged("TargetCurrencyCode");
                    }
                }
            }


            public string TargetCurrencyName
            {
                get => targetCurrencyName;
                set
                {
                    if (targetCurrencyName != value)
                    {
                        targetCurrencyName = value;
                        OnPropertyChanged("TargetCurrencyName");
                    }
                }
            }


            public decimal Rate
            {
                get => rate;
                set
                {
                    if (rate != value)
                    {
                        rate = value;
                        OnPropertyChanged("Rate");
                    }
                }
            }


            public DateTime FromDateTime
            {
                get => fromDateTime;
                set
                {
                    if (fromDateTime != value)
                    {
                        fromDateTime = value;
                        OnPropertyChanged("FromDateTime");
                    }
                }
            }


            public DateTime? ToDateTime
            {
                get => toDateTime;
                set
                {
                    if (toDateTime != value)
                    {
                        toDateTime = value;
                        OnPropertyChanged("ToDateTime");
                    }
                }
            }


            public bool? AttachmentExists
            {
                get => attachmentExists;
                set
                {
                    if (attachmentExists != value)
                    {
                        attachmentExists = value;
                        OnPropertyChanged("AttachmentExists");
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
                        OnPropertyChanged("Description");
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
                        OnPropertyChanged("DeleteIndexer");
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


