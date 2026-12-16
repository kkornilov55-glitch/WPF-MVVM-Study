using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    class Color
    {
        public string Name { get; init; }
        public string Code { get; init; }
        public Color(string name, string code)
        {
            Name = name;
            Code = code;
        }
    }
}
