using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace KolbernMLA.KolDataAccess.SystemAdmin
{

  
    public class Rank : INotifyPropertyChanged
    {
        private string _id;
        private string _code;
        private string _name;
        private int _positionNo;
        private string _crewCategoryID;
        private string _crewCategoryCode;
        private string _deptID;
        private string _deptCode;
        private string _deptName;
        private string _description;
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

        public int PositionNo
        {
            get { return _positionNo; }
            set { _positionNo = value; OnPropertyChanged(nameof(PositionNo)); }
        }

        public string CrewCategoryID
        {
            get { return _crewCategoryID; }
            set { _crewCategoryID = value; OnPropertyChanged(nameof(CrewCategoryID)); }
        }

        public string CrewCategoryCode
        {
            get { return _crewCategoryCode; }
            set { _crewCategoryCode = value; OnPropertyChanged(nameof(CrewCategoryCode)); }
        }

        public string DeptID
        {
            get { return _deptID; }
            set { _deptID = value; OnPropertyChanged(nameof(DeptID)); }
        }

        public string DeptCode
        {
            get { return _deptCode; }
            set { _deptCode = value; OnPropertyChanged(nameof(DeptCode)); }
        }

        public string DeptName
        {
            get { return _deptName; }
            set { _deptName = value; OnPropertyChanged(nameof(DeptName)); }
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
