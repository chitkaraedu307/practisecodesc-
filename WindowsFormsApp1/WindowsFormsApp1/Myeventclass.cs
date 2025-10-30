using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Myeventclass
    {
        //create a delegate
        public delegate void mycustomdel(string msg);
        //create an event which uses delegate
        //public event delgatename event name
        public event mycustomdel myevt;

        public void subscribe()
        {
            string[] st = { "message1", "message2", "message3" };
            foreach (string s in st)
            {
                Thread.Sleep(5000);
                myevt(s);
            }

        }
    }
}
