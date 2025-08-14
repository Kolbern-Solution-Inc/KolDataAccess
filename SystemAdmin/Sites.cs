using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    
    public class Sites : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private DateTime? _dateIncorporated;
        private string? _sitegroupID;
        private string? _siteGroupCode;
        private string? _siteSubTypeID;
        private string? _siteSubTypeCode;
        private string? _siteSubTypeName;
        private string? _ownerID;
        private string? _ownerCode;
        private string _ownerName;
        private string _iMONo;
        private string _image;
        private int? _chartAccommodationRow;
        private int? _chartAccommodationColumn;
        private int? _chartERRow;
        private int? _chartERColumn;
        private int? _chartCargoBallastRow;
        private int? _chartCargoBallastColumn;
        private int? _chartMainDeckRow;
        private int? _chartMainDeckColumn;
        private int? _chartHullRow;
        private int? _chartHullColumn;
        private string? _email;
        private bool _isActive;
        private bool? _isSpotVessel;
        private string? _description;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; OnPropertyChanged(nameof(Code)); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public DateTime? DateIncorporated
        {
            get { return _dateIncorporated; }
            set { _dateIncorporated = value; OnPropertyChanged(nameof(DateIncorporated)); }
        }

        public string? SitegroupID
        {
            get { return _sitegroupID; }
            set { _sitegroupID = value; OnPropertyChanged(nameof(SitegroupID)); }
        }

        public string? SiteGroupCode
        {
            get { return _siteGroupCode; }
            set { _siteGroupCode = value; OnPropertyChanged(nameof(SiteGroupCode)); }
        }

       /* public string? SiteGroupName
        {
            get { return _siteGroupName; }
            set { _siteGroupName = value; OnPropertyChanged(nameof(SiteGroupName)); }
        }*/

        public string? SiteSubTypeID
        {
            get { return _siteSubTypeID; }
            set { _siteSubTypeID = value; OnPropertyChanged(nameof(SiteSubTypeID)); }
        }

        public string? SiteSubTypeCode
        {
            get { return _siteSubTypeCode; }
            set { _siteSubTypeCode = value; OnPropertyChanged(nameof(SiteSubTypeCode)); }
        }

        public string? SiteSubTypeName
        {
            get { return _siteSubTypeName; }
            set { _siteSubTypeName = value; OnPropertyChanged(nameof(SiteSubTypeName)); }
        }

        public string? OwnerID
        {
            get { return _ownerID; }
            set { _ownerID = value; OnPropertyChanged(nameof(OwnerID)); }
        }

        public string? OwnerCode
        {
            get { return _ownerCode; }
            set { _ownerCode = value; OnPropertyChanged(nameof(OwnerCode)); }
        }

        public string? OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; OnPropertyChanged(nameof(OwnerName)); }
        }

        public string? IMONo
        {
            get { return _iMONo; }
            set { _iMONo = value; OnPropertyChanged(nameof(IMONo)); }
        }

        public string? Image
        {
            get { return _image; }
            set { _image = value; OnPropertyChanged(nameof(Image)); }
        }

        public int? ChartAccommodationRow
        {
            get { return _chartAccommodationRow; }
            set { _chartAccommodationRow = value; OnPropertyChanged(nameof(ChartAccommodationRow)); }
        }

        public int? ChartAccommodationColumn
        {
            get { return _chartAccommodationColumn; }
            set { _chartAccommodationColumn = value; OnPropertyChanged(nameof(ChartAccommodationColumn)); }
        }

        public int? ChartERRow
        {
            get { return _chartERRow; }
            set { _chartERRow = value; OnPropertyChanged(nameof(ChartERRow)); }
        }

        public int? ChartERColumn
        {
            get { return _chartERColumn; }
            set { _chartERColumn = value; OnPropertyChanged(nameof(ChartERColumn)); }
        }

        public int? ChartCargoBallastRow
        {
            get { return _chartCargoBallastRow; }
            set { _chartCargoBallastRow = value; OnPropertyChanged(nameof(ChartCargoBallastRow)); }
        }

        public int? ChartCargoBallastColumn
        {
            get { return _chartCargoBallastColumn; }
            set { _chartCargoBallastColumn = value; OnPropertyChanged(nameof(ChartCargoBallastColumn)); }
        }

        public int? ChartMainDeckRow
        {
            get { return _chartMainDeckRow; }
            set { _chartMainDeckRow = value; OnPropertyChanged(nameof(ChartMainDeckRow)); }
        }

        public int? ChartMainDeckColumn
        {
            get { return _chartMainDeckColumn; }
            set { _chartMainDeckColumn = value; OnPropertyChanged(nameof(ChartMainDeckColumn)); }
        }

        public int? ChartHullRow
        {
            get { return _chartHullRow; }
            set { _chartHullRow = value; OnPropertyChanged(nameof(ChartHullRow)); }
        }

        public int? ChartHullColumn
        {
            get { return _chartHullColumn; }
            set { _chartHullColumn = value; OnPropertyChanged(nameof(ChartHullColumn)); }
        }

        public string? Email
        {
            get { return _email; }
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
        }

        public bool? IsSpotVessel
        {
            get { return _isSpotVessel; }
            set { _isSpotVessel = value; OnPropertyChanged(nameof(IsSpotVessel)); }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
