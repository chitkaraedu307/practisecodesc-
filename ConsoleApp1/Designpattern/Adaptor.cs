using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{


    class OlderClass
    {
        public void ShowDetails(string data)
        {
            Console.WriteLine("older class method called"+data);
        }
    }
    interface IMyInter
    {
        void ShowDetails(string data);
    }

    class NewClass : IMyInter
    {
        public void ShowDetails(string data)
        {
            Console.WriteLine("older method called " + data);
        }
    }
    internal class Adaptor : IMyInter
    {
        OlderClass obj;
        public Adaptor (OlderClass o)
        {
            obj = o;
        }
        public void ShowDetails(string data)
        {
            obj.ShowDetails(data);

        }

    }
}
