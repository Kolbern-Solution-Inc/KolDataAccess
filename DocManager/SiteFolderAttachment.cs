using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.DocManager
{
    

    public class SiteFolderAttachment : INotifyPropertyChanged
    {
        private string _id;
        private string _siteFolderID;
        private string _attachmentID;
        private string _siteCode;
        private string _folderCode;
        private string _attachmentCode;
        private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteFolderID
        {
            get => _siteFolderID;
            set
            {
                if (_siteFolderID != value)
                {
                    _siteFolderID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AttachmentID
        {
            get => _attachmentID;
            set
            {
                if (_attachmentID != value)
                {
                    _attachmentID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SiteCode
        {
            get => _siteCode;
            set
            {
                if (_siteCode != value)
                {
                    _siteCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string FolderCode
        {
            get => _folderCode;
            set
            {
                if (_folderCode != value)
                {
                    _folderCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AttachmentCode
        {
            get => _attachmentCode;
            set
            {
                if (_attachmentCode != value)
                {
                    _attachmentCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DeleteIndexer
        {
            get => _deleteIndexer;
            set
            {
                if (_deleteIndexer != value)
                {
                    _deleteIndexer = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
