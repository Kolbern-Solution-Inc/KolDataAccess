using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

    public class Company 
    {
        public string Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; }
        //public string? Logo { get; set; }
      //  public string? Status { get; set; }
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
        public string? Province { get; set; }
        public string? CityID { get; set; }
        public string? CityCode { get; set; }
        public string? CityName { get; set; }
        public string? CountryName { get; set; }
        public string? Zip { get; set; }
        public string? PhoneTypeID1 { get; set; }
        public string? PhoneTypeID2 { get; set; }
        public string? PhoneTypeID3 { get; set; }
        public string? PhoneTypeCode1 { get; set; }
        public string? PhoneTypeCode2 { get; set; }
        public string? PhoneTypeCode3 { get; set; }
        public string? PhoneTypeName1 { get; set; }
        public string? PhoneTypeName2 { get; set; }
        public string? PhoneTypeName3 { get; set; }
        public string? Phone1 { get; set; }
        public string? Phone2 { get; set; }
        public string? Phone3 { get; set; }
        public string? FaxTypeID1 { get; set; }
        public string? FaxTypeID2 { get; set; }
        public string? FaxTypeCode1 { get; set; }
        public string? FaxTypeCode2 { get; set; }
        public string? FaxTypeName1 { get; set; }
        public string? FaxTypeName2 { get; set; }
        public string? Fax1 { get; set; }
        public string? Fax2 { get; set; }
        public string? Website { get; set; }
        public string? Email { get; set; }
        public string? Email1 { get; set; }
       // public string? Trn { get; set; }
       /// <summary>
       /// /public string? VendorSpecializationIDs { get; set; }
       /// 
      //  public string? VendorSpecializationCodes { get; set; }
       // public string? VendorSpecializationNames { get; set; }
        public string? MachineBrandIDs { get; set; }
        public string? MachineBrandCodes { get; set; }
        public string? VendorAreaIDs { get; set; }
      //  public string? VendorAreaNames { get; set; }
        public string? ClassIDs { get; set; }
        public string? ClassCodes { get; set; }
        public string? ClassNames { get; set; }
       // public string? Phone24Hr { get; set; }
        public string? Contact1Pos { get; set; }
        public string? Contact2Pos { get; set; }
       // public string? Skype1 { get; set; }
      //  public string? Skype2 { get; set; }
        public bool? AttachmentExists { get; set; }
        public string? Description { get; set; }
      //  public int? ExcelLineNo { get; set; }
        public string DeleteIndexer { get; set; } = "00000000-0000-0000-0000-000000000000";
    }
}