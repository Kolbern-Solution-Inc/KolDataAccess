using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.SystemData
{
    internal class EmailTypeAlertType : INotifyPropertyChanged
    {
    private string id;
    private string emailTypeID;
    private string alertTypeID;
    private string emailTypeName;
    private string alertTypeCode;
    private bool isMngmtAlert;
    private decimal? interval;
    private string intervalTypeID;
    private string intervalTypeCode;
    private string intervalTypeName;
    private string objectTypeID;
    private string objectTypeCode;
    private string objectTypeName;
    private string moduleCode;
    private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

    public string ID
    {
        get { return id; }
        set { id = value; OnPropertyChanged(nameof(ID)); }
    }

    public string EmailTypeID
    {
        get { return emailTypeID; }
        set { emailTypeID = value; OnPropertyChanged(nameof(EmailTypeID)); }
    }

    public string AlertTypeID
    {
        get { return alertTypeID; }
        set { alertTypeID = value; OnPropertyChanged(nameof(AlertTypeID)); }
    }

    public string EmailTypeName
    {
        get { return emailTypeName; }
        set { emailTypeName = value; OnPropertyChanged(nameof(EmailTypeName)); }
    }

    public string AlertTypeCode
    {
        get { return alertTypeCode; }
        set { alertTypeCode = value; OnPropertyChanged(nameof(AlertTypeCode)); }
    }

    public bool IsMngmtAlert
    {
        get { return isMngmtAlert; }
        set { isMngmtAlert = value; OnPropertyChanged(nameof(IsMngmtAlert)); }
    }

    public decimal? Interval
    {
        get { return interval; }
        set { interval = value; OnPropertyChanged(nameof(Interval)); }
    }

    public string IntervalTypeID
    {
        get { return intervalTypeID; }
        set { intervalTypeID = value; OnPropertyChanged(nameof(IntervalTypeID)); }
    }

    public string IntervalTypeCode
    {
        get { return intervalTypeCode; }
        set { intervalTypeCode = value; OnPropertyChanged(nameof(IntervalTypeCode)); }
    }

    public string IntervalTypeName
    {
        get { return intervalTypeName; }
        set { intervalTypeName = value; OnPropertyChanged(nameof(IntervalTypeName)); }
    }

    public string ObjectTypeID
    {
        get { return objectTypeID; }
        set { objectTypeID = value; OnPropertyChanged(nameof(ObjectTypeID)); }
    }

    public string ObjectTypeCode
    {
        get { return objectTypeCode; }
        set { objectTypeCode = value; OnPropertyChanged(nameof(ObjectTypeCode)); }
    }

    public string ObjectTypeName
    {
        get { return objectTypeName; }
        set { objectTypeName = value; OnPropertyChanged(nameof(ObjectTypeName)); }
    }

    public string ModuleCode
    {
        get { return moduleCode; }
        set { moduleCode = value; OnPropertyChanged(nameof(ModuleCode)); }
    }

    public string DeleteIndexer
    {
        get { return deleteIndexer; }
        set { deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
}
