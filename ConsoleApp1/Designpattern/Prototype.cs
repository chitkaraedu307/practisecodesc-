using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{
    internal class Prototype
    {
        public string MName { get; set; }
        public int  Price { get; set; }
        public string Company { get; set; }
         
        public object Clone() { return this.MemberwiseClone(); }
    }
}
