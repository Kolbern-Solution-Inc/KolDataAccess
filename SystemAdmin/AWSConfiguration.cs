using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemAdmin
{
 public class AWSConfiguration : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _awsAccessKeyID;
        private string _awsSecretKeyID;
        private string _awsRegion;
        private string _awsBucketName;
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

        public string AWSAccessKeyID
        {
            get { return _awsAccessKeyID; }
            set { _awsAccessKeyID = value; OnPropertyChanged(nameof(AWSAccessKeyID)); }
        }

        public string AWSSecretKeyID
        {
            get { return _awsSecretKeyID; }
            set { _awsSecretKeyID = value; OnPropertyChanged(nameof(AWSSecretKeyID)); }
        }

        public string AWSRegion
        {
            get { return _awsRegion; }
            set { _awsRegion = value; OnPropertyChanged(nameof(AWSRegion)); }
        }

        public string AWSBucketName
        {
            get { return _awsBucketName; }
            set { _awsBucketName = value; OnPropertyChanged(nameof(AWSBucketName)); }
        }

        public string DeleteIndexer
        {
            get { return _deleteIndexer; }
            set { _deleteIndexer = value; OnPropertyChanged(nameof(DeleteIndexer)); }
        }

        public AWSConfiguration()
        {
            DeleteIndexer = "00000000-0000-0000-0000-000000000000";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
