using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ado.net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            connecteddemo c = new connecteddemo();
            //c.display();
            //c.insert();
            //c.delete();
            //    c.showdata();
            //c.procedure();
            Disconnecteddemo d= new Disconnecteddemo();
            d.showdata();
            //d.search();
            //d.delete();
            //d.Addrecord();
            d.searchbyname();
        }
    }
}
