using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class CompanyCompanyType : INotifyPropertyChanged
    {
        private string id;
        private string companyId;
        private string companyCode;
        private string companyTypeId;
        private string companyTypeCode;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string CompanyID
        {
            get { return companyId; }
            set
            {
                if (companyId != value)
                {
                    companyId = value;
                    OnPropertyChanged(nameof(CompanyID));
                }
            }
        }

        public string CompanyCode
        {
            get { return companyCode; }
            set
            {
                if (companyCode != value)
                {
                    companyCode = value;
                    OnPropertyChanged(nameof(CompanyCode));
                }
            }
        }

        public string CompanyTypeID
        {
            get { return companyTypeId; }
            set
            {
                if (companyTypeId != value)
                {
                    companyTypeId = value;
                    OnPropertyChanged(nameof(CompanyTypeID));
                }
            }
        }

        public string CompanyTypeCode
        {
            get { return companyTypeCode; }
            set
            {
                if (companyTypeCode != value)
                {
                    companyTypeCode = value;
                    OnPropertyChanged(nameof(CompanyTypeCode));
                }
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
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
