using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;


namespace KolbernMLA.KolDataAccess.SystemData
{
     public class Window : INotifyPropertyChanged
        {
            private string _id;
            private string? _code;
            private string? _name;
            private bool _isForLink;
            private string? _identifierID;
            private string? _identifierCode;
            private string? _description;
            private string? _deleteIndexer ="00000000-0000-0000-0000-000000000000";

            public event PropertyChangedEventHandler PropertyChanged;

            public string ID
            {
                get { return _id; }
                set
                {
                    _id = value;
                    OnPropertyChanged(nameof(ID));
                }
            }

            public string? Code
            {
                get { return _code; }
                set
                {
                    _code = value;
                    OnPropertyChanged(nameof(Code));
                }
            }

            public string? Name
            {
                get { return _name; }
                set
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }

            public bool IsForLink
            {
                get { return _isForLink; }
                set
                {
                    _isForLink = value;
                    OnPropertyChanged(nameof(IsForLink));
                }
            }

            public string? IdentifierID
            {
                get { return _identifierID; }
                set
                {
                    _identifierID = value;
                    OnPropertyChanged(nameof(IdentifierID));
                }
            }

            public string? IdentifierCode
            {
                get { return _identifierCode; }
                set
                {
                    _identifierCode = value;
                    OnPropertyChanged(nameof(IdentifierCode));
                }
            }

            public string? Description
            {
                get { return _description; }
                set
                {
                    _description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }

            public string? DeleteIndexer
            {
                get { return _deleteIndexer; }
                set
                {
                    _deleteIndexer = value;
                    OnPropertyChanged(nameof(DeleteIndexer));
                }
            }

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
