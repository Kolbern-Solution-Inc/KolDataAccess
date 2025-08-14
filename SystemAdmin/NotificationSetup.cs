using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
  public class NotificationSetup : INotifyPropertyChanged
        {
            private string id;
            private string notificationID;
            private string notificationCode;
            private string notificationName;
            private string notificationObjectTypeID;
            private string objectTypeID;
            private string objectTypeCode;
            private string objectTypeName;
            private string condition;
            private int? responseDays;
            private string displayMsg;
            private bool hasNotificationDescChanged;
            private bool isNotificationDescMore;
            private string notificationDescription;
            private string description;
            private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return id; }
                set { id = value; OnPropertyChanged(nameof(ID)); }
            }

            public string NotificationID
            {
                get { return notificationID; }
                set { notificationID = value; OnPropertyChanged(nameof(NotificationID)); }
            }

            public string NotificationCode
            {
                get { return notificationCode; }
                set { notificationCode = value; OnPropertyChanged(nameof(NotificationCode)); }
            }

            public string NotificationName
            {
                get { return notificationName; }
                set { notificationName = value; OnPropertyChanged(nameof(NotificationName)); }
            }

            public string NotificationObjectTypeID
            {
                get { return notificationObjectTypeID; }
                set { notificationObjectTypeID = value; OnPropertyChanged(nameof(NotificationObjectTypeID)); }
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

            public string Condition
            {
                get { return condition; }
                set { condition = value; OnPropertyChanged(nameof(Condition)); }
            }

            public int? ResponseDays
            {
                get { return responseDays; }
                set { responseDays = value; OnPropertyChanged(nameof(ResponseDays)); }
            }

            public string DisplayMsg
            {
                get { return displayMsg; }
                set { displayMsg = value; OnPropertyChanged(nameof(DisplayMsg)); }
            }

            public bool HasNotificationDescChanged
            {
                get { return hasNotificationDescChanged; }
                set { hasNotificationDescChanged = value; OnPropertyChanged(nameof(HasNotificationDescChanged)); }
            }

            public bool IsNotificationDescMore
            {
                get { return isNotificationDescMore; }
                set { isNotificationDescMore = value; OnPropertyChanged(nameof(IsNotificationDescMore)); }
            }

            public string NotificationDescription
            {
                get { return notificationDescription; }
                set { notificationDescription = value; OnPropertyChanged(nameof(NotificationDescription)); }
            }

            public string Description
            {
                get { return description; }
                set { description = value; OnPropertyChanged(nameof(Description)); }
            }

            public string DeleteIndexer
            {
                get { return deleteIndexer; }
                set { deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

  }


