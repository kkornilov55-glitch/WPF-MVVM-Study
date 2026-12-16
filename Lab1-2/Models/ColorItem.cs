using Lab1.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Models
{
    public class ColorItem : ObservableObject
    {
        private string _name = string.Empty;
        private string _code = "#FFFFFF";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Code
        {
            get => _code;
            set => SetProperty(ref _code, value);
        }

        public ColorItem() { }

        public ColorItem(string name, string code)
        {
            _name = name;
            _code = code;
        }

        public ColorItem Clone() => new ColorItem(Name, Code);
    }
}
