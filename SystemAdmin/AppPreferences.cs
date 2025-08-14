using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
namespace KolbernMLA.KolDataAccess.SystemAdmin
{

        public class AppPreferences : INotifyPropertyChanged
        {
            private string _id;
            private string? _folder;
            private string? _replicationFolder;
            private int _attachmentSizeWarning;
            private int _attachmentSizeLimit;
            private string? _logoURL;
            private string? _appDataURL;
            private bool _useCrewManagement;
            private bool _checkRankDocument;
            private bool _checkSiteDocument;
            private bool _isReqReviewRequired;
            private bool _isReqApprovalRequired;
            private bool _isRFQApprovalRequired;
            private bool _isPOReadyForApprovalRequired;
            private bool _isPOApprovalRequired;
            private bool _useSafeManningAlert;
            private string? _rFQExportFolder;
            private string? _rFQImportFolder;
            private string? _pOExportFolder;
            private string? _copyAllEmailsTo;
            private bool _useForms;
            private bool _canWOCloseAfterCompletion;
           // private bool _showOverdueJobsInChart;
            private bool? _enableGlobalRFQExport;
            private bool _useOwnerAddressInRFQExport;
            private string? _reportsFolder;
            //private string? _reportsFTP;
            private string? _reportsFTPUserName;
            private string? _reportsFTPPW;
            private int? _reportsFTPPort;
            private bool _isWRH;
            private bool _isReporting;
            private bool _isDocManPDF;
            private bool? _isPMSVisible;
            private bool _isAdhocPurchasing;
            private bool _isCrewingAgent;
            private string? _fileStorageType;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            public string ID
            {
                get => _id;
                set
                {
                    if (_id != value)
                    {
                        _id = value;
                        OnPropertyChanged(nameof(ID));
                    }
                }
            }

            public string? Folder
            {
                get => _folder;
                set
                {
                    if (_folder != value)
                    {
                        _folder = value;
                        OnPropertyChanged(nameof(Folder));
                    }
                }
            }

            public string? ReplicationFolder
            {
                get => _replicationFolder;
                set
                {
                    if (_replicationFolder != value)
                    {
                        _replicationFolder = value;
                        OnPropertyChanged(nameof(ReplicationFolder));
                    }
                }
            }

            public int AttachmentSizeWarning
            {
                get => _attachmentSizeWarning;
                set
                {
                    if (_attachmentSizeWarning != value)
                    {
                        _attachmentSizeWarning = value;
                        OnPropertyChanged(nameof(AttachmentSizeWarning));
                    }
                }
            }

            public int AttachmentSizeLimit
            {
                get => _attachmentSizeLimit;
                set
                {
                    if (_attachmentSizeLimit != value)
                    {
                        _attachmentSizeLimit = value;
                        OnPropertyChanged(nameof(AttachmentSizeLimit));
                    }
                }
            }

            public string? LogoURL
            {
                get => _logoURL;
                set
                {
                    if (_logoURL != value)
                    {
                        _logoURL = value;
                        OnPropertyChanged(nameof(LogoURL));
                    }
                }
            }

            public string? AppDataURL
            {
                get => _appDataURL;
                set
                {
                    if (_appDataURL != value)
                    {
                        _appDataURL = value;
                        OnPropertyChanged(nameof(AppDataURL));
                    }
                }
            }

            public bool UseCrewManagement
            {
                get => _useCrewManagement;
                set
                {
                    if (_useCrewManagement != value)
                    {
                        _useCrewManagement = value;
                        OnPropertyChanged(nameof(UseCrewManagement));
                    }
                }
            }

            public bool CheckRankDocument
            {
                get => _checkRankDocument;
                set
                {
                    if (_checkRankDocument != value)
                    {
                        _checkRankDocument = value;
                        OnPropertyChanged(nameof(CheckRankDocument));
                    }
                }
            }

            public bool CheckSiteDocument
            {
                get => _checkSiteDocument;
                set
                {
                    if (_checkSiteDocument != value)
                    {
                        _checkSiteDocument = value;
                        OnPropertyChanged(nameof(CheckSiteDocument));
                    }
                }
            }

            public bool IsReqReviewRequired
            {
                get => _isReqReviewRequired;
                set
                {
                    if (_isReqReviewRequired != value)
                    {
                        _isReqReviewRequired = value;
                        OnPropertyChanged(nameof(IsReqReviewRequired));
                    }
                }
            }

            public bool IsReqApprovalRequired
            {
                get => _isReqApprovalRequired;
                set
                {
                    if (_isReqApprovalRequired != value)
                    {
                        _isReqApprovalRequired = value;
                        OnPropertyChanged(nameof(IsReqApprovalRequired));
                    }
                }
            }

            public bool IsRFQApprovalRequired
            {
                get => _isRFQApprovalRequired;
                set
                {
                    if (_isRFQApprovalRequired != value)
                    {
                        _isRFQApprovalRequired = value;
                        OnPropertyChanged(nameof(IsRFQApprovalRequired));
                    }
                }
            }

            public bool IsPOReadyForApprovalRequired
            {
                get => _isPOReadyForApprovalRequired;
                set
                {
                    if (_isPOReadyForApprovalRequired != value)
                    {
                        _isPOReadyForApprovalRequired = value;
                        OnPropertyChanged(nameof(IsPOReadyForApprovalRequired));
                    }
                }
            }

            public bool IsPOApprovalRequired
            {
                get => _isPOApprovalRequired;
                set
                {
                    if (_isPOApprovalRequired != value)
                    {
                        _isPOApprovalRequired = value;
                        OnPropertyChanged(nameof(IsPOApprovalRequired));
                    }
                }
            }

            public bool UseSafeManningAlert
            {
                get => _useSafeManningAlert;
                set
                {
                    if (_useSafeManningAlert != value)
                    {
                        _useSafeManningAlert = value;
                        OnPropertyChanged(nameof(UseSafeManningAlert));
                    }
                }
            }

            public string? RFQExportFolder
            {
                get => _rFQExportFolder;
                set
                {
                    if (_rFQExportFolder != value)
                    {
                        _rFQExportFolder = value;
                        OnPropertyChanged(nameof(RFQExportFolder));
                    }
                }
            }

            public string? RFQImportFolder
            {
                get => _rFQImportFolder;
                set
                {
                    if (_rFQImportFolder != value)
                    {
                        _rFQImportFolder = value;
                        OnPropertyChanged(nameof(RFQImportFolder));
                    }
                }
            }

            public string? POExportFolder
            {
                get => _pOExportFolder;
                set
                {
                    if (_pOExportFolder != value)
                    {
                        _pOExportFolder = value;
                        OnPropertyChanged(nameof(POExportFolder));
                    }
                }
            }

            public string? CopyAllEmailsTo
            {
                get => _copyAllEmailsTo;
                set
                {
                    if (_copyAllEmailsTo != value)
                    {
                        _copyAllEmailsTo = value;
                        OnPropertyChanged(nameof(CopyAllEmailsTo));
                    }
                }
            }

            public bool UseForms
            {
                get => _useForms;
                set
                {
                    if (_useForms != value)
                    {
                        _useForms = value;
                        OnPropertyChanged(nameof(UseForms));
                    }
                }
            }

            public bool CanWOCloseAfterCompletion
            {
                get => _canWOCloseAfterCompletion;
                set
                {
                    if (_canWOCloseAfterCompletion != value)
                    {
                        _canWOCloseAfterCompletion = value;
                        OnPropertyChanged(nameof(CanWOCloseAfterCompletion));
                    }
                }
            }

           /* public bool ShowOverdueJobsInChart
            {
                get => _showOverdueJobsInChart;
                set
                {
                    if (_showOverdueJobsInChart != value)
                    {
                        _showOverdueJobsInChart = value;
                        OnPropertyChanged(nameof(ShowOverdueJobsInChart));
                    }
                }
            }
           */
            public bool? EnableGlobalRFQExport
            {
                get => _enableGlobalRFQExport;
                set
                {
                    if (_enableGlobalRFQExport != value)
                    {
                        _enableGlobalRFQExport = value;
                        OnPropertyChanged(nameof(EnableGlobalRFQExport));
                    }
                }
            }

            public bool UseOwnerAddressInRFQExport
            {
                get => _useOwnerAddressInRFQExport;
                set
                {
                    if (_useOwnerAddressInRFQExport != value)
                    {
                        _useOwnerAddressInRFQExport = value;
                        OnPropertyChanged(nameof(UseOwnerAddressInRFQExport));
                    }
                }
            }

            public string? ReportsFolder
            {
                get => _reportsFolder;
                set
                {
                    if (_reportsFolder != value)
                    {
                        _reportsFolder = value;
                        OnPropertyChanged(nameof(ReportsFolder));
                    }
                }
            }

        /* public string? ReportsFTP
         {
             get => _reportsFTP;
             set
             {
                 if (_reportsFTP != value)
                 {
                     _reportsFTP = value;
                     OnPropertyChanged(nameof(ReportsFTP));
                 }
             }
         }

         public string? ReportsFTPUserName
         {
             get => _reportsFTPUserName;
             set
             {
                 if (_reportsFTPUserName != value)
                 {
                     _reportsFTPUserName = value;
                     OnPropertyChanged(nameof(ReportsFTPUserName));
                 }
             }
         } */
        /* public string ReportsFTPPW
         {
             get => _reportsFTPPW;
             set
             {
                 if (_reportsFTPPW != value)
                 {
                     _reportsFTPPW = value;
                     OnPropertyChanged(nameof(ReportsFTPPW));
                 }
             }
         }

         public int? ReportsFTPPort
         {
             get => _reportsFTPPort;
             set
             {
                 if (_reportsFTPPort != value)
                 {
                     _reportsFTPPort = value;
                     OnPropertyChanged(nameof(ReportsFTPPort));
                 }
             }
         }
        */

      
        public bool IsWRH
            {
                get => _isWRH;
                set
                {
                    if (_isWRH != value)
                    {
                        _isWRH = value;
                        OnPropertyChanged(nameof(IsWRH));
                    }
                }
            }

            public bool IsReporting
            {
                get => _isReporting;
                set
                {
                    if (_isReporting != value)
                    {
                        _isReporting = value;
                        OnPropertyChanged(nameof(IsReporting));
                    }
                }
            }

            public bool IsDocManPDF
            {
                get => _isDocManPDF;
                set
                {
                    if (_isDocManPDF != value)
                    {
                        _isDocManPDF = value;
                        OnPropertyChanged(nameof(IsDocManPDF));
                    }
                }
            }

            public bool? IsPMSVisible
            {
                get => _isPMSVisible;
                set
                {
                    if (_isPMSVisible != value)
                    {
                        _isPMSVisible = value;
                        OnPropertyChanged(nameof(IsPMSVisible));
                    }
                }
            }

            public bool IsAdhocPurchasing
            {
                get => _isAdhocPurchasing;
                set
                {
                    if (_isAdhocPurchasing != value)
                    {
                        _isAdhocPurchasing = value;
                        OnPropertyChanged(nameof(IsAdhocPurchasing));
                    }
                }
            }

            public bool IsCrewingAgent
            {
                get => _isCrewingAgent;
                set
                {
                    if (_isCrewingAgent != value)
                    {
                        _isCrewingAgent = value;
                        OnPropertyChanged(nameof(IsCrewingAgent));
                    }
                }
            }

            public string? FileStorageType
            {
                get => _fileStorageType;
                set
                {
                    if (_fileStorageType != value)
                    {
                        _fileStorageType = value;
                        OnPropertyChanged(nameof(FileStorageType));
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
                        OnPropertyChanged(nameof(DeleteIndexer));
                    }
                }
            }
        }
    }
