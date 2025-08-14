
using System;
using System.ComponentModel;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class RegulationTarget : INotifyPropertyChanged
        {
            private string _id;
            private string _regulationID;
            private string _regulationName;
            private string _regulationTargetTypeID1;
            private string _regulationTargetTypeCode1;
            private string _targetID1;
            private string _target1Name;
            private string _regulationTargetTypeID2;
            private string _regulationTargetTypeCode2;
            private string _targetID2;
            private string _target2Name;
            private string _regulationTargetTypeID3;
            private string _regulationTargetTypeCode3;
            private string _targetID3;
            private string _target3Name;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set { _id = value; OnPropertyChanged(nameof(ID)); }
            }

            public string RegulationID
            {
                get { return _regulationID; }
                set { _regulationID = value; OnPropertyChanged(nameof(RegulationID)); }
            }

            public string RegulationName
            {
                get { return _regulationName; }
                set { _regulationName = value; OnPropertyChanged(nameof(RegulationName)); }
            }

            public string RegulationTargetTypeID1
            {
                get { return _regulationTargetTypeID1; }
                set { _regulationTargetTypeID1 = value; OnPropertyChanged(nameof(RegulationTargetTypeID1)); }
            }

            public string RegulationTargetTypeCode1
            {
                get { return _regulationTargetTypeCode1; }
                set { _regulationTargetTypeCode1 = value; OnPropertyChanged(nameof(RegulationTargetTypeCode1)); }
            }

            public string TargetID1
            {
                get { return _targetID1; }
                set { _targetID1 = value; OnPropertyChanged(nameof(TargetID1)); }
            }

            public string Target1Name
            {
                get { return _target1Name; }
                set { _target1Name = value; OnPropertyChanged(nameof(Target1Name)); }
            }

            public string RegulationTargetTypeID2
            {
                get { return _regulationTargetTypeID2; }
                set { _regulationTargetTypeID2 = value; OnPropertyChanged(nameof(RegulationTargetTypeID2)); }
            }

            public string RegulationTargetTypeCode2
            {
                get { return _regulationTargetTypeCode2; }
                set { _regulationTargetTypeCode2 = value; OnPropertyChanged(nameof(RegulationTargetTypeCode2)); }
            }

            public string TargetID2
            {
                get { return _targetID2; }
                set { _targetID2 = value; OnPropertyChanged(nameof(TargetID2)); }
            }

            public string Target2Name
            {
                get { return _target2Name; }
                set { _target2Name = value; OnPropertyChanged(nameof(Target2Name)); }
            }

            public string RegulationTargetTypeID3
            {
                get { return _regulationTargetTypeID3; }
                set { _regulationTargetTypeID3 = value; OnPropertyChanged(nameof(RegulationTargetTypeID3)); }
            }

            public string RegulationTargetTypeCode3
            {
                get { return _regulationTargetTypeCode3; }
                set { _regulationTargetTypeCode3 = value; OnPropertyChanged(nameof(RegulationTargetTypeCode3)); }
            }

            public string TargetID3
            {
                get { return _targetID3; }
                set { _targetID3 = value; OnPropertyChanged(nameof(TargetID3)); }
            }

            public string Target3Name
            {
                get { return _target3Name; }
                set { _target3Name = value; OnPropertyChanged(nameof(Target3Name)); }
            }

            public string Description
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

