using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.AdminData
{
    public class Suggestion : INotifyPropertyChanged
    {
        private string id;
        private string code;
        private string name;
        private string suggestionSubCategoryID;
        private string suggestionSubCategoryCode;
        private string suggestionSubCategoryName;
        private string suggestionCategoryCode;
        private string suggestionCategoryName;
        private int srNo;
        private string suggestionForObjectTypeID;
        private string suggestedByID;
        private string suggestedByFirstName;
        private string suggestedByLastName;
        private string description;
        private string comment;
        private string deleteIndexer = "00000000-0000-0000-0000-000000000000";

        public string ID
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        public string Code
        {
            get { return code; }
            set
            {
                code = value;
                OnPropertyChanged(nameof(Code));
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string SuggestionSubCategoryID
        {
            get { return suggestionSubCategoryID; }
            set
            {
                suggestionSubCategoryID = value;
                OnPropertyChanged(nameof(SuggestionSubCategoryID));
            }
        }

        public string SuggestionSubCategoryCode
        {
            get { return suggestionSubCategoryCode; }
            set
            {
                suggestionSubCategoryCode = value;
                OnPropertyChanged(nameof(SuggestionSubCategoryCode));
            }
        }

        public string SuggestionSubCategoryName
        {
            get { return suggestionSubCategoryName; }
            set
            {
                suggestionSubCategoryName = value;
                OnPropertyChanged(nameof(SuggestionSubCategoryName));
            }
        }

        public string SuggestionCategoryCode
        {
            get { return suggestionCategoryCode; }
            set
            {
                suggestionCategoryCode = value;
                OnPropertyChanged(nameof(SuggestionCategoryCode));
            }
        }

        public string SuggestionCategoryName
        {
            get { return suggestionCategoryName; }
            set
            {
                suggestionCategoryName = value;
                OnPropertyChanged(nameof(SuggestionCategoryName));
            }
        }

        public int SrNo
        {
            get { return srNo; }
            set
            {
                srNo = value;
                OnPropertyChanged(nameof(SrNo));
            }
        }

        public string SuggestionForObjectTypeID
        {
            get { return suggestionForObjectTypeID; }
            set
            {
                suggestionForObjectTypeID = value;
                OnPropertyChanged(nameof(SuggestionForObjectTypeID));
            }
        }

        public string SuggestedByID
        {
            get { return suggestedByID; }
            set
            {
                suggestedByID = value;
                OnPropertyChanged(nameof(SuggestedByID));
            }
        }

        public string SuggestedByFirstName
        {
            get { return suggestedByFirstName; }
            set
            {
                suggestedByFirstName = value;
                OnPropertyChanged(nameof(SuggestedByFirstName));
            }
        }

        public string SuggestedByLastName
        {
            get { return suggestedByLastName; }
            set
            {
                suggestedByLastName = value;
                OnPropertyChanged(nameof(SuggestedByLastName));
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        public string Comment
        {
            get { return comment; }
            set
            {
                comment = value;
                OnPropertyChanged(nameof(Comment));
            }
        }

        public string DeleteIndexer
        {
            get { return deleteIndexer; }
            set
            {
                deleteIndexer = value;
                OnPropertyChanged(nameof(DeleteIndexer));
            }
        }

        // Implement INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
