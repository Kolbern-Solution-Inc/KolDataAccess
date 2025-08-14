using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
   

    public class SiteShort : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string? name;
        private string? identifierID;
        private string? identifierName;
        private string? iconCode;
        private string? siteTypeID;
        private string? siteSubTypeCode;
        private string? siteSubTypeName;
        private string? siteGroupCode;
        private string? siteGroupName;
        private bool isActive;
        private bool isSpotVessel;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ID
        {
            get => id;
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }

        public string IdentifierID
        {
            get => identifierID;
            set
            {
                if (identifierID != value)
                {
                    identifierID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string IdentifierName
        {
            get => identifierName;
            set
            {
                if (identifierName != value)
                {
                    identifierName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string IconCode
        {
            get => iconCode;
            set
            {
                if (iconCode != value)
                {
                    iconCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteTypeID
        {
            get => siteTypeID;
            set
            {
                if (siteTypeID != value)
                {
                    siteTypeID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteSubTypeCode
        {
            get => siteSubTypeCode;
            set
            {
                if (siteSubTypeCode != value)
                {
                    siteSubTypeCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteSubTypeName
        {
            get => siteSubTypeName;
            set
            {
                if (siteSubTypeName != value)
                {
                    siteSubTypeName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteGroupCode
        {
            get => siteGroupCode;
            set
            {
                if (siteGroupCode != value)
                {
                    siteGroupCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteGroupName
        {
            get => siteGroupName;
            set
            {
                if (siteGroupName != value)
                {
                    siteGroupName = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsActive
        {
            get => isActive;
            set
            {
                if (isActive != value)
                {
                    isActive = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSpotVessel
        {
            get => isSpotVessel;
            set
            {
                if (isSpotVessel != value)
                {
                    isSpotVessel = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
                }
            }
        }
    }

}
