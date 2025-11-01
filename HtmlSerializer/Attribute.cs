using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class Attribute
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public Attribute(string key, string value)
        {
            Key = key;
            Value = value;
        }
        public Attribute() { }
    }
}
