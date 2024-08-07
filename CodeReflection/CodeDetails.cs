using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KolbernMLA.KolDataAccess.CodeReflection
{
    public class CodeDetails : INotifyPropertyChanged
    {
        private string _id;
        private string _assemblyName;
        private string _className;
        private string _name;
        private string _type;
        private string _returnType;
        private string _parameters;
        private string _remarks;

        public string ID
        {
            get { return _id; }
            set { _id = value; OnPropertyChanged(nameof(ID)); }
        }

        public string AssemblyName
        {
            get { return _assemblyName; }
            set { _assemblyName = value; OnPropertyChanged(nameof(AssemblyName)); }
        }

        public string ClassName
        {
            get { return _className; }
            set { _className = value; OnPropertyChanged(nameof(ClassName)); }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string Type
        {
            get { return _type; }
            set { _type = value; OnPropertyChanged(nameof(Type)); }
        }

        public string ReturnType
        {
            get { return _returnType; }
            set { _returnType = value; OnPropertyChanged(nameof(ReturnType)); }
        }

        public string Parameters
        {
            get { return _parameters; }
            set { _parameters = value; OnPropertyChanged(nameof(Parameters)); }
        }

        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value; OnPropertyChanged(nameof(Remarks)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
