using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
        public class SuggestionSubCategory : INotifyPropertyChanged
        {
            private string _id;
            private string _code;
            private string _name;
            private string _suggestionCategoryID;
            private string _suggestionCategoryCode;
            private string _suggestionCategoryName;
            private string _description;
            private string _deleteIndexer = "00000000-0000-0000-0000-000000000000";

            public string ID
            {
                get { return _id; }
                set { _id = value; NotifyPropertyChanged(nameof(ID)); }
            }

            public string Code
            {
                get { return _code; }
                set { _code = value; NotifyPropertyChanged(nameof(Code)); }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; NotifyPropertyChanged(nameof(Name)); }
            }

            public string SuggestionCategoryID
            {
                get { return _suggestionCategoryID; }
                set { _suggestionCategoryID = value; NotifyPropertyChanged(nameof(SuggestionCategoryID)); }
            }

            public string SuggestionCategoryCode
            {
                get { return _suggestionCategoryCode; }
                set { _suggestionCategoryCode = value; NotifyPropertyChanged(nameof(SuggestionCategoryCode)); }
            }

            public string SuggestionCategoryName
            {
                get { return _suggestionCategoryName; }
                set { _suggestionCategoryName = value; NotifyPropertyChanged(nameof(SuggestionCategoryName)); }
            }

            public string Description
            {
                get { return _description; }
                set { _description = value; NotifyPropertyChanged(nameof(Description)); }
            }

            public string DeleteIndexer
            {
                get { return _deleteIndexer; }
                set { _deleteIndexer = value; NotifyPropertyChanged(nameof(DeleteIndexer)); }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            private void NotifyPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

