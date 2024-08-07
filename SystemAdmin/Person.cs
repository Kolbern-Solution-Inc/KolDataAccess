using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{
    public class Person : INotifyPropertyChanged
    {
        private string _id;
        private string? _firstName;
        private string? _middleName;
        private string _lastName;
        private string? _name;
        private string? _nationalityCountryID;
        private string? _nationalityCountryCode;
        private string? _nationalityCountryName;
        private string? _nextOfKinID;
        private string? _nOKRelationship;
        private string? _siteID;
        private string? _siteCode;
        private string? _siteName;
        private string? _deptID;
        private string? _deptCode;
        private string? _deptName;
        private string? _positionID;
        private string? _positionCode;
        private string? _positionName;
        private int? _positionNo;
        private string? _suffixCode;
        private bool? _isPrefix;
        private DateTime? _signOnDate;
        private DateTime? _signOffDate;
        private DateTime? _dateCrewActivity;
        private string? _crewActivityID;
        private string? _crewActivityCode;
        private string _identityCode;
        private string? _ssn;
        private string? _passportNo;
        private DateTime? _passportIssueDate;
        private DateTime? _passportExpiryDate;
        private DateTime? _dob;
        private string? _titleID;
        private string? _titleCode;
        private string? _titleName;
        private string? _sexID;
        private string? _sexCode;
        private string? _sexName;
        private bool? _isUser;
        private bool _isFloatingStaff;
        private string? _logIn;
        private string? _password;
        private string? _employmentTypeID;
        private string? _employmentTypeCode;
        private string? _employeeNumber;
        private string? _rankID;
        private string? _rankCode;
        private string? _rankName;
        private string? _fileID;
        private string? _fileIDWithExtension;
        private string? _fileName;
        private string? _fileExtension;
        private int? _fileSize;
        private string? _siteDeptPositionSuffixID;
        private string? _phone1;
        private string? _phoneTypeID1;
        private string? _phoneTypeCode1;
        private string? _phone2;
        private string? _phoneTypeID2;
        private string? _phoneTypeCode2;
        private string? _phone3;
        private string? _phoneTypeID3;
        private string? _phoneTypeCode3;
        private string? _phone4;
        private string? _phoneTypeID4;
        private string? _phoneTypeCode4;
        private string? _fax1;
        private string? _faxTypeID1;
        private string? _faxTypeCode1;
        private string? _fax2;
        private string? _faxTypeID2;
        private string? _faxTypeCode2;
        private string? _email1;
        private string? _email2;
        private string? _media1;
        private string? _media2;
        private string? _media3;
        private string? _media4;
        private string? _website;
        private string? _identifierID;
        private string? _addressID1;
        private string? _add1Line1;
        private string? _add1Line2;
        private string? _add1Line3;
        private string? _add1CityID;
        private string? _add1CityCode;
        private string? _add1CityName;
        private string? _add1CityNameFreeText;
        private string? _add1ProvinceID;
        private string? _add1ProvinceCode;
        private string? _add1ProvinceName;
        private string? _add1ProvinceNameFreeText;
        private string? _add1CountryID;
        private string? _add1CountryCode;
        private string? _add1CountryName;
        private string? _add1Zip;
        private string? _add1DeleteIndexer;
        private string? _addressID2;
        private string? _add2Line1;
        private string? _add2Line2;
        private string? _add2Line3;
        private string? _add2CityID;
        private string? _add2CityCode;
        private string? _add2CityName;
        private string? _add2CityNameFreeText;
        private string? _add2ProvinceID;
        private string? _add2ProvinceCode;
        private string? _add2ProvinceName;
        private string? _add2ProvinceNameFreeText;
        private string? _add2CountryID;
        private string? _add2CountryCode;
        private string? _add2CountryName;
        private string? _add2Zip;
        private string? _add2DeleteIndexer;
        private bool? _attachmentExists;
        private DateTime? _dateLastSignOff;
        private string? _cityLastSignOff;
        private string? _countryLastSignOff;
        private string? _siteLastSignOff;
        private string? _description;
        private string? _deleteIndexer;
        private string? _dobCityID;
        private string? _dobCityCode;
        private string? _dobCityName;
        private string? _dobProvinceID;
        private string? _dobProvinceCode;
        private string? _dobProvinceName;
        private string? _dobCountryID;
        private string? _dobCountryCode;
        private string? _dobCountryName;
        private string? _dobCityText;
        private string? _dobProvinceText;

        public string ID { get => _id; set { _id = value; OnPropertyChanged(nameof(ID)); } }
        public string? FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(nameof(FirstName)); } }
        public string? MiddleName { get => _middleName; set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); } }
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(nameof(LastName)); } }
        public string? Name { get => _name; set { _name = value; OnPropertyChanged(nameof(Name)); } }
        public string? NationalityCountryID { get => _nationalityCountryID; set { _nationalityCountryID = value; OnPropertyChanged(nameof(NationalityCountryID)); } }
        public string? NationalityCountryCode { get => _nationalityCountryCode; set { _nationalityCountryCode = value; OnPropertyChanged(nameof(NationalityCountryCode)); } }
        public string? NationalityCountryName { get => _nationalityCountryName; set { _nationalityCountryName = value; OnPropertyChanged(nameof(NationalityCountryName)); } }
        public string? NextOfKinID { get => _nextOfKinID; set { _nextOfKinID = value; OnPropertyChanged(nameof(NextOfKinID)); } }
        public string? NOKRelationship { get => _nOKRelationship; set { _nOKRelationship = value; OnPropertyChanged(nameof(NOKRelationship)); } }
        public string? SiteID { get => _siteID; set { _siteID = value; OnPropertyChanged(nameof(SiteID)); } }
        public string? SiteCode { get => _siteCode; set { _siteCode = value; OnPropertyChanged(nameof(SiteCode)); } }
        public string? SiteName { get => _siteName; set { _siteName = value; OnPropertyChanged(nameof(SiteName)); } }
        public string? DeptID { get => _deptID; set { _deptID = value; OnPropertyChanged(nameof(DeptID)); } }
        public string? DeptCode { get => _deptCode; set { _deptCode = value; OnPropertyChanged(nameof(DeptCode)); } }
        public string? DeptName { get => _deptName; set { _deptName = value; OnPropertyChanged(nameof(DeptName)); } }
        public string? PositionID { get => _positionID; set { _positionID = value; OnPropertyChanged(nameof(PositionID)); } }
        public string? PositionCode { get => _positionCode; set { _positionCode = value; OnPropertyChanged(nameof(PositionCode)); } }
        public string? PositionName { get => _positionName; set { _positionName = value; OnPropertyChanged(nameof(PositionName)); } }
        public int? PositionNo { get => _positionNo; set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); } }
        public string? SuffixCode { get => _suffixCode; set { _suffixCode = value; OnPropertyChanged(nameof(SuffixCode)); } }
        public bool? IsPrefix { get => _isPrefix; set { _isPrefix = value; OnPropertyChanged(nameof(IsPrefix)); } }
        public DateTime? SignOnDate { get => _signOnDate; set { _signOnDate = value; OnPropertyChanged(nameof(SignOnDate)); } }
        public DateTime? SignOffDate { get => _signOffDate; set { _signOffDate = value; OnPropertyChanged(nameof(SignOffDate)); } }
        public DateTime? DateCrewActivity { get => _dateCrewActivity; set { _dateCrewActivity = value; OnPropertyChanged(nameof(DateCrewActivity)); } }
        public string? CrewActivityID { get => _crewActivityID; set { _crewActivityID = value; OnPropertyChanged(nameof(CrewActivityID)); } }
        public string? CrewActivityCode { get => _crewActivityCode; set { _crewActivityCode = value; OnPropertyChanged(nameof(CrewActivityCode)); } }
        public string IdentityCode { get => _identityCode; set { _identityCode = value; OnPropertyChanged(nameof(IdentityCode)); } }
        public string? SSN { get => _ssn; set { _ssn = value; OnPropertyChanged(nameof(SSN)); } }
        public string? PassportNo { get => _passportNo; set { _passportNo = value; OnPropertyChanged(nameof(PassportNo)); } }
        public DateTime? PassportIssueDate { get => _passportIssueDate; set { _passportIssueDate = value; OnPropertyChanged(nameof(PassportIssueDate)); } }
        public DateTime? PassportExpiryDate { get => _passportExpiryDate; set { _passportExpiryDate = value; OnPropertyChanged(nameof(PassportExpiryDate)); } }
        public DateTime? DOB { get => _dob; set { _dob = value; OnPropertyChanged(nameof(DOB)); } }
        public string? TitleID { get => _titleID; set { _titleID = value; OnPropertyChanged(nameof(TitleID)); } }
        public string? TitleCode { get => _titleCode; set { _titleCode = value; OnPropertyChanged(nameof(TitleCode)); } }
        public string? TitleName { get => _titleName; set { _titleName = value; OnPropertyChanged(nameof(TitleName)); } }
        public string? SexID { get => _sexID; set { _sexID = value; OnPropertyChanged(nameof(SexID)); } }
        public string? SexCode { get => _sexCode; set { _sexCode = value; OnPropertyChanged(nameof(SexCode)); } }
        public string? SexName { get => _sexName; set { _sexName = value; OnPropertyChanged(nameof(SexName)); } }
        public bool? IsUser { get => _isUser; set { _isUser = value; OnPropertyChanged(nameof(IsUser)); } }
        public bool IsFloatingStaff { get => _isFloatingStaff; set { _isFloatingStaff = value; OnPropertyChanged(nameof(IsFloatingStaff)); } }
        public string? LogIn { get => _logIn; set { _logIn = value; OnPropertyChanged(nameof(LogIn)); } }
        public string? Password { get => _password; set { _password = value; OnPropertyChanged(nameof(Password)); } }
        public string? EmploymentTypeID { get => _employmentTypeID; set { _employmentTypeID = value; OnPropertyChanged(nameof(EmploymentTypeID)); } }
        public string? EmploymentTypeCode { get => _employmentTypeCode; set { _employmentTypeCode = value; OnPropertyChanged(nameof(EmploymentTypeCode)); } }
        public string? EmployeeNumber { get => _employeeNumber; set { _employeeNumber = value; OnPropertyChanged(nameof(EmployeeNumber)); } }
        public string? RankID { get => _rankID; set { _rankID = value; OnPropertyChanged(nameof(RankID)); } }
        public string? RankCode { get => _rankCode; set { _rankCode = value; OnPropertyChanged(nameof(RankCode)); } }
        public string? RankName { get => _rankName; set { _rankName = value; OnPropertyChanged(nameof(RankName)); } }
        public string? FileID { get => _fileID; set { _fileID = value; OnPropertyChanged(nameof(FileID)); } }
        public string? FileIDWithExtension { get => _fileIDWithExtension; set { _fileIDWithExtension = value; OnPropertyChanged(nameof(FileIDWithExtension)); } }
        public string? FileName { get => _fileName; set { _fileName = value; OnPropertyChanged(nameof(FileName)); } }
        public string? FileExtension { get => _fileExtension; set { _fileExtension = value; OnPropertyChanged(nameof(FileExtension)); } }
        public int? FileSize { get => _fileSize; set { _fileSize = value; OnPropertyChanged(nameof(FileSize)); } }
        public string? SiteDeptPositionSuffixID { get => _siteDeptPositionSuffixID; set { _siteDeptPositionSuffixID = value; OnPropertyChanged(nameof(SiteDeptPositionSuffixID)); } }
        public string? Phone1 { get => _phone1; set { _phone1 = value; OnPropertyChanged(nameof(Phone1)); } }
        public string? PhoneTypeID1 { get => _phoneTypeID1; set { _phoneTypeID1 = value; OnPropertyChanged(nameof(PhoneTypeID1)); } }
        public string? PhoneTypeCode1 { get => _phoneTypeCode1; set { _phoneTypeCode1 = value; OnPropertyChanged(nameof(PhoneTypeCode1)); } }
        public string? Phone2 { get => _phone2; set { _phone2 = value; OnPropertyChanged(nameof(Phone2)); } }
        public string? PhoneTypeID2 { get => _phoneTypeID2; set { _phoneTypeID2 = value; OnPropertyChanged(nameof(PhoneTypeID2)); } }
        public string? PhoneTypeCode2 { get => _phoneTypeCode2; set { _phoneTypeCode2 = value; OnPropertyChanged(nameof(PhoneTypeCode2)); } }
        public string? Phone3 { get => _phone3; set { _phone3 = value; OnPropertyChanged(nameof(Phone3)); } }
        public string? PhoneTypeID3 { get => _phoneTypeID3; set { _phoneTypeID3 = value; OnPropertyChanged(nameof(PhoneTypeID3)); } }
        public string? PhoneTypeCode3 { get => _phoneTypeCode3; set { _phoneTypeCode3 = value; OnPropertyChanged(nameof(PhoneTypeCode3)); } }
        public string? Phone4 { get => _phone4; set { _phone4 = value; OnPropertyChanged(nameof(Phone4)); } }
        public string? PhoneTypeID4 { get => _phoneTypeID4; set { _phoneTypeID4 = value; OnPropertyChanged(nameof(PhoneTypeID4)); } }
        public string? PhoneTypeCode4 { get => _phoneTypeCode4; set { _phoneTypeCode4 = value; OnPropertyChanged(nameof(PhoneTypeCode4)); } }
        public string? Fax1 { get => _fax1; set { _fax1 = value; OnPropertyChanged(nameof(Fax1)); } }
        public string? FaxTypeID1 { get => _faxTypeID1; set { _faxTypeID1 = value; OnPropertyChanged(nameof(FaxTypeID1)); } }
        public string? FaxTypeCode1 { get => _faxTypeCode1; set { _faxTypeCode1 = value; OnPropertyChanged(nameof(FaxTypeCode1)); } }
        public string? Fax2 { get => _fax2; set { _fax2 = value; OnPropertyChanged(nameof(Fax2)); } }
        public string? FaxTypeID2 { get => _faxTypeID2; set { _faxTypeID2 = value; OnPropertyChanged(nameof(FaxTypeID2)); } }
        public string? FaxTypeCode2 { get => _faxTypeCode2; set { _faxTypeCode2 = value; OnPropertyChanged(nameof(FaxTypeCode2)); } }
        public string? Email1 { get => _email1; set { _email1 = value; OnPropertyChanged(nameof(Email1)); } }
        public string? Email2 { get => _email2; set { _email2 = value; OnPropertyChanged(nameof(Email2)); } }
        public string? Media1 { get => _media1; set { _media1 = value; OnPropertyChanged(nameof(Media1)); } }
        public string? Media2 { get => _media2; set { _media2 = value; OnPropertyChanged(nameof(Media2)); } }
        public string? Media3 { get => _media3; set { _media3 = value; OnPropertyChanged(nameof(Media3)); } }
        public string? Media4 { get => _media4; set { _media4 = value; OnPropertyChanged(nameof(Media4)); } }
        public string? Website { get => _website; set { _website = value; OnPropertyChanged(nameof(Website)); } }
        public string? IdentifierID { get => _identifierID; set { _identifierID = value; OnPropertyChanged(nameof(IdentifierID)); } }
        public string? AddressID1 { get => _addressID1; set { _addressID1 = value; OnPropertyChanged(nameof(AddressID1)); } }
        public string? Add1Line1 { get => _add1Line1; set { _add1Line1 = value; OnPropertyChanged(nameof(Add1Line1)); } }
        public string? Add1Line2 { get => _add1Line2; set { _add1Line2 = value; OnPropertyChanged(nameof(Add1Line2)); } }
        public string? Add1Line3 { get => _add1Line3; set { _add1Line3 = value; OnPropertyChanged(nameof(Add1Line3)); } }
        public string? Add1CityID { get => _add1CityID; set { _add1CityID = value; OnPropertyChanged(nameof(Add1CityID)); } }
        public string? Add1CityCode { get => _add1CityCode; set { _add1CityCode = value; OnPropertyChanged(nameof(Add1CityCode)); } }
        public string? Add1CityName { get => _add1CityName; set { _add1CityName = value; OnPropertyChanged(nameof(Add1CityName)); } }
        public string? Add1CityNameFreeText { get => _add1CityNameFreeText; set { _add1CityNameFreeText = value; OnPropertyChanged(nameof(Add1CityNameFreeText)); } }
        public string? Add1ProvinceID { get => _add1ProvinceID; set { _add1ProvinceID = value; OnPropertyChanged(nameof(Add1ProvinceID)); } }
        public string? Add1ProvinceCode { get => _add1ProvinceCode; set { _add1ProvinceCode = value; OnPropertyChanged(nameof(Add1ProvinceCode)); } }
        public string? Add1ProvinceName { get => _add1ProvinceName; set { _add1ProvinceName = value; OnPropertyChanged(nameof(Add1ProvinceName)); } }
        public string? Add1ProvinceNameFreeText { get => _add1ProvinceNameFreeText; set { _add1ProvinceNameFreeText = value; OnPropertyChanged(nameof(Add1ProvinceNameFreeText)); } }
        public string? Add1CountryID { get => _add1CountryID; set { _add1CountryID = value; OnPropertyChanged(nameof(Add1CountryID)); } }
        public string? Add1CountryCode { get => _add1CountryCode; set { _add1CountryCode = value; OnPropertyChanged(nameof(Add1CountryCode)); } }
        public string? Add1CountryName { get => _add1CountryName; set { _add1CountryName = value; OnPropertyChanged(nameof(Add1CountryName)); } }
        public string? Add1Zip { get => _add1Zip; set { _add1Zip = value; OnPropertyChanged(nameof(Add1Zip)); } }
        public string? Add1DeleteIndexer { 
            get => _add1DeleteIndexer; 
            set { _add1DeleteIndexer = value; 
                OnPropertyChanged(nameof(Add1DeleteIndexer)); } }
        public string? AddressID2 { get => _addressID2; set { _addressID2 = value; OnPropertyChanged(nameof(AddressID2)); } }
        public string? Add2Line1 { get => _add2Line1; set { _add2Line1 = value; OnPropertyChanged(nameof(Add2Line1)); } }
        public string? Add2Line2 { get => _add2Line2; set { _add2Line2 = value; OnPropertyChanged(nameof(Add2Line2)); } }
        public string? Add2Line3 { get => _add2Line3; set { _add2Line3 = value; OnPropertyChanged(nameof(Add2Line3)); } }
        public string? Add2CityID { get => _add2CityID; set { _add2CityID = value; OnPropertyChanged(nameof(Add2CityID)); } }
        public string? Add2CityCode { get => _add2CityCode; set { _add2CityCode = value; OnPropertyChanged(nameof(Add2CityCode)); } }
        public string? Add2CityName { get => _add2CityName; set { _add2CityName = value; OnPropertyChanged(nameof(Add2CityName)); } }
        public string? Add2CityNameFreeText { get => _add2CityNameFreeText; set { _add2CityNameFreeText = value; OnPropertyChanged(nameof(Add2CityNameFreeText)); } }
        public string? Add2ProvinceID { get => _add2ProvinceID; set { _add2ProvinceID = value; OnPropertyChanged(nameof(Add2ProvinceID)); } }
        public string? Add2ProvinceCode { get => _add2ProvinceCode; set { _add2ProvinceCode = value; OnPropertyChanged(nameof(Add2ProvinceCode)); } }
        public string? Add2ProvinceName { get => _add2ProvinceName; set { _add2ProvinceName = value; OnPropertyChanged(nameof(Add2ProvinceName)); } }
        public string? Add2ProvinceNameFreeText { get => _add2ProvinceNameFreeText; set { _add2ProvinceNameFreeText = value; OnPropertyChanged(nameof(Add2ProvinceNameFreeText)); } }
        public string? Add2CountryID { get => _add2CountryID; set { _add2CountryID = value; OnPropertyChanged(nameof(Add2CountryID)); } }
        public string? Add2CountryCode { get => _add2CountryCode; set { _add2CountryCode = value; OnPropertyChanged(nameof(Add2CountryCode)); } }
        public string? Add2CountryName { get => _add2CountryName; set { _add2CountryName = value; OnPropertyChanged(nameof(Add2CountryName)); } }
        public string? Add2Zip { get => _add2Zip; set { _add2Zip = value; OnPropertyChanged(nameof(Add2Zip)); } }
        public string? Add2DeleteIndexer { get => _add2DeleteIndexer; set { _add2DeleteIndexer = value; OnPropertyChanged(nameof(Add2DeleteIndexer)); } }
        public bool? AttachmentExists { get => _attachmentExists; set { _attachmentExists = value; OnPropertyChanged(nameof(AttachmentExists)); } }
       // public DateTime? DateLastSignOff { get => _dateLastSignOff; set { _dateLastSignOff = value; OnPropertyChanged(nameof(DateLastSignOff)); } }
       // public string? CityLastSignOff { get => _cityLastSignOff; set { _cityLastSignOff = value; OnPropertyChanged(nameof(CityLastSignOff)); } }
       // public string? CountryLastSignOff { get => _countryLastSignOff; set { _countryLastSignOff = value; OnPropertyChanged(nameof(CountryLastSignOff)); } }
       // public string? SiteLastSignOff { get => _siteLastSignOff; set { _siteLastSignOff = value; OnPropertyChanged(nameof(SiteLastSignOff)); } }
        public string? Description { get => _description; set { _description = value; OnPropertyChanged(nameof(Description)); } }
        public string? DeleteIndexer { get => _deleteIndexer; set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); } }
        public string? DOBCityID { get => _dobCityID; set { _dobCityID = value; OnPropertyChanged(nameof(DOBCityID)); } }
        public string? DOBCityCode { get => _dobCityCode; set { _dobCityCode = value; OnPropertyChanged(nameof(DOBCityCode)); } }
        public string? DOBCityName { get => _dobCityName; set { _dobCityName = value; OnPropertyChanged(nameof(DOBCityName)); } }
        public string? DOBProvinceID { get => _dobProvinceID; set { _dobProvinceID = value; OnPropertyChanged(nameof(DOBProvinceID)); } }
        public string? DOBProvinceCode { get => _dobProvinceCode; set { _dobProvinceCode = value; OnPropertyChanged(nameof(DOBProvinceCode)); } }
        public string? DOBProvinceName { get => _dobProvinceName; set { _dobProvinceName = value; OnPropertyChanged(nameof(DOBProvinceName)); } }
        public string? DOBCountryID { get => _dobCountryID; set { _dobCountryID = value; OnPropertyChanged(nameof(DOBCountryID)); } }
        public string? DOBCountryCode { get => _dobCountryCode; set { _dobCountryCode = value; OnPropertyChanged(nameof(DOBCountryCode)); } }
        public string? DOBCountryName { get => _dobCountryName; set { _dobCountryName = value; OnPropertyChanged(nameof(DOBCountryName)); } }
        public string? DOBCityText { get => _dobCityText; set { _dobCityText = value; OnPropertyChanged(nameof(DOBCityText)); } }
        public string? DOBProvinceText { get => _dobProvinceText; set { _dobProvinceText = value; OnPropertyChanged(nameof(DOBProvinceText)); } }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
