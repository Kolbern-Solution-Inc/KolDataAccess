
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{

    public class VesselParticulars : INotifyPropertyChanged
    {
        private string _id;
        private string _siteID;
        private string _code;
        private string _name;
        private string _ownerID;
        private string _ownerCode;
        private string _ownerName;
        private string _principalID;
        private string _principalCode;
        private string _principalName;
        private string _flagStateCountryID;
        private string _flagStateCountryCode;
        private string _flagStateCountryName;
        private string _classID;
        private string _classCode;
        private string _className;
        private string _siteSubTypeCode;
        private string _siteSubTypeName;
        private string _imoNo;
        private string _callSign;
        private string _engineID;
        private string _engineCode;
        private DateTime? _buildDate;
        private decimal? _dwt;
        private decimal? _grt;
        private decimal? _nrt;
        private decimal? _bhp;
        private string _portOfRegistryID;
        private string _portOfRegistryName;
        private string _builderID;
        private string _builderName;
        private string _designerID;
        private string _designerName;
        private string _propellerPitchUnitID;
        private string _propellerPitchUnitCode;
        private string _propellerPitchUnitName;
        private decimal? _propellerPitch;
        private int? _noOfME;
        private bool _deleteIndexer ;

        public string ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }
        }

        public string SiteID
        {
            get { return _siteID; }
            set
            {
                if (_siteID != value)
                {
                    _siteID = value;
                    OnPropertyChanged(nameof(SiteID));
                }
            }
        }

        public string Code
        {
            get { return _code; }
            set
            {
                if (_code != value)
                {
                    _code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string OwnerID
        {
            get { return _ownerID; }
            set
            {
                if (_ownerID != value)
                {
                    _ownerID = value;
                    OnPropertyChanged(nameof(OwnerID));
                }
            }
        }

        public string OwnerCode
        {
            get { return _ownerCode; }
            set
            {
                if (_ownerCode != value)
                {
                    _ownerCode = value;
                    OnPropertyChanged(nameof(OwnerCode));
                }
            }
        }

        public string OwnerName
        {
            get { return _ownerName; }
            set
            {
                if (_ownerName != value)
                {
                    _ownerName = value;
                    OnPropertyChanged(nameof(OwnerName));
                }
            }
        }

        public string PrincipalID
        {
            get { return _principalID; }
            set
            {
                if (_principalID != value)
                {
                    _principalID = value;
                    OnPropertyChanged(nameof(PrincipalID));
                }
            }
        }

        public string PrincipalCode
        {
            get { return _principalCode; }
            set
            {
                if (_principalCode != value)
                {
                    _principalCode = value;
                    OnPropertyChanged(nameof(PrincipalCode));
                }
            }
        }

        public string PrincipalName
        {
            get { return _principalName; }
            set
            {
                if (_principalName != value)
                {
                    _principalName = value;
                    OnPropertyChanged(nameof(PrincipalName));
                }
            }
        }

        public string FlagStateCountryID
        {
            get { return _flagStateCountryID; }
            set
            {
                if (_flagStateCountryID != value)
                {
                    _flagStateCountryID = value;
                    OnPropertyChanged(nameof(FlagStateCountryID));
                }
            }
        }

        public string FlagStateCountryCode
        {
            get { return _flagStateCountryCode; }
            set
            {
                if (_flagStateCountryCode != value)
                {
                    _flagStateCountryCode = value;
                    OnPropertyChanged(nameof(FlagStateCountryCode));
                }
            }
        }

        public string FlagStateCountryName
        {
            get { return _flagStateCountryName; }
            set
            {
                if (_flagStateCountryName != value)
                {
                    _flagStateCountryName = value;
                    OnPropertyChanged(nameof(FlagStateCountryName));
                }
            }
        }

        public string ClassID
        {
            get { return _classID; }
            set
            {
                if (_classID != value)
                {
                    _classID = value;
                    OnPropertyChanged(nameof(ClassID));
                }
            }
        }

        public string ClassCode
        {
            get { return _classCode; }
            set
            {
                if (_classCode != value)
                {
                    _classCode = value;
                    OnPropertyChanged(nameof(ClassCode));
                }
            }
        }

        public string ClassName
        {
            get { return _className; }
            set
            {
                if (_className != value)
                {
                    _className = value;
                    OnPropertyChanged(nameof(ClassName));
                }
            }
        }

        public string SiteSubTypeCode
        {
            get { return _siteSubTypeCode; }
            set
            {
                if (_siteSubTypeCode != value)
                {
                    _siteSubTypeCode = value;
                    OnPropertyChanged(nameof(SiteSubTypeCode));
                }
            }
        }

        public string SiteSubTypeName
        {
            get { return _siteSubTypeName; }
            set
            {
                if (_siteSubTypeName != value)
                {
                    _siteSubTypeName = value;
                    OnPropertyChanged(nameof(SiteSubTypeName));
                }
            }
        }

        public string IMONo
        {
            get { return _imoNo; }
            set
            {
                if (_imoNo != value)
                {
                    _imoNo = value;
                    OnPropertyChanged(nameof(IMONo));
                }
            }
        }

        public string CallSign
        {
            get { return _callSign; }
            set
            {
                if (_callSign != value)
                {
                    _callSign = value;
                    OnPropertyChanged(nameof(CallSign));
                }
            }
        }

        public string EngineID
        {
            get { return _engineID; }
            set
            {
                if (_engineID != value)
                {
                    _engineID = value;
                    OnPropertyChanged(nameof(EngineID));
                }
            }
        }

        public string EngineCode
        {
            get { return _engineCode; }
            set
            {
                if (_engineCode != value)
                {
                    _engineCode = value;
                    OnPropertyChanged(nameof(EngineCode));
                }
            }
        }

        public DateTime? BuildDate
        {
            get { return _buildDate; }
            set
            {
                if (_buildDate != value)
                {
                    _buildDate = value;
                    OnPropertyChanged(nameof(BuildDate));
                }
            }
        }

        public decimal? DWT
        {
            get { return _dwt; }
            set
            {
                if (_dwt != value)
                {
                    _dwt = value;
                    OnPropertyChanged(nameof(DWT));
                }
            }
        }

        public decimal? GRT
        {
            get { return _grt; }
            set
            {
                if (_grt != value)
                {
                    _grt = value;
                    OnPropertyChanged(nameof(GRT));
                }
            }
        }

        public decimal? NRT
        {
            get { return _nrt; }
            set
            {
                if (_nrt != value)
                {
                    _nrt = value;
                    OnPropertyChanged(nameof(NRT));
                }
            }
        }

        public decimal? BHP
        {
            get { return _bhp; }
            set
            {
                if (_bhp != value)
                {
                    _bhp = value;
                    OnPropertyChanged(nameof(BHP));
                }
            }
        }

        public string PortOfRegistryID
        {
            get { return _portOfRegistryID; }
            set
            {
                if (_portOfRegistryID != value)
                {
                    _portOfRegistryID = value;
                    OnPropertyChanged(nameof(PortOfRegistryID));
                }
            }
        }

        public string PortOfRegistryName
        {
            get { return _portOfRegistryName; }
            set
            {
                if (_portOfRegistryName != value)
                {
                    _portOfRegistryName = value;
                    OnPropertyChanged(nameof(PortOfRegistryName));
                }
            }
        }

        public string BuilderID
        {
            get { return _builderID; }
            set
            {
                if (_builderID != value)
                {
                    _builderID = value;
                    OnPropertyChanged(nameof(BuilderID));
                }
            }
        }

        public string BuilderName
        {
            get { return _builderName; }
            set
            {
                if (_builderName != value)
                {
                    _builderName = value;
                    OnPropertyChanged(nameof(BuilderName));
                }
            }
        }

        public string DesignerID
        {
            get { return _designerID; }
            set
            {
                if (_designerID != value)
                {
                    _designerID = value;
                    OnPropertyChanged(nameof(DesignerID));
                }
            }
        }

        public string DesignerName
        {
            get { return _designerName; }
            set
            {
                if (_designerName != value)
                {
                    _designerName = value;
                    OnPropertyChanged(nameof(DesignerName));
                }
            }
        }

        public decimal? PropellerPitch
        {
            get { return _propellerPitch; }
            set
            {
                if (_propellerPitch != value)
                {
                    _propellerPitch = value;
                    OnPropertyChanged(nameof(PropellerPitch));
                }
            }
        }

        public string PropellerPitchUnitID
        {
            get { return _propellerPitchUnitID; }
            set
            {
                if (_propellerPitchUnitID != value)
                {
                    _propellerPitchUnitID = value;
                    OnPropertyChanged(nameof(PropellerPitchUnitID));
                }
            }
        }

        public string PropellerPitchUnitCode
        {
            get { return _propellerPitchUnitCode; }
            set
            {
                if (_propellerPitchUnitCode != value)
                {
                    _propellerPitchUnitCode = value;
                    OnPropertyChanged(nameof(PropellerPitchUnitCode));
                }
            }
        }

        public string PropellerPitchUnitName
        {
            get { return _propellerPitchUnitName; }
            set
            {
                if (_propellerPitchUnitName != value)
                {
                    _propellerPitchUnitName = value;
                    OnPropertyChanged(nameof(PropellerPitchUnitName));
                }
            }
        }

        public int? NoOfME
        {
            get { return _noOfME; }
            set
            {
                if (_noOfME != value)
                {
                    _noOfME = value;
                    OnPropertyChanged(nameof(NoOfME));
                }
            }
        }

        public bool DeleteIndexer
        {
            get { return _deleteIndexer; }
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
