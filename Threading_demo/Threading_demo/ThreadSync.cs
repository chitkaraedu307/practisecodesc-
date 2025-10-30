using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Threading_demo
{
    internal class ThreadSync
    {

        public void filehandling()
        {//does some file handling
            //Monitor.Enter(this);
            lock (this)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(Thread.CurrentThread.Name + " " + i);
                    Thread.Sleep(1000);
                }
            }
            //Monitor.Exit(this);
        }
    }
}
