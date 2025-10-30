using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Delegates
{
   public class emp
    {
        public emp() { }
        [XmlAttribute("ID")]
        public int ID { get; set; }
        public string Name { get; set; }
        [XmlAttribute("Dept")]
        public string Dept { get; set; }
        [XmlIgnore]
        public int salary { get; set; }

       
    }
    public class ipl
    {
        public ipl() { }

        public int teamid { get; set; }
        public string teamname { get; set; }
        public string state { get; set; }
        public string captain { get; set; }
    }                                                
}
