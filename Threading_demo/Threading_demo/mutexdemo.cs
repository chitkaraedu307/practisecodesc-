using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    internal class mutexdemo
    {
        Mutex m = new Mutex(true, "hi");
        public void Myapp()
        {
            try
            {
                if (!m.WaitOne(1000))
                {
                    Console.WriteLine(" this application is already running");
                }
                else
                {
                    Console.WriteLine(" running the application");
                   
                }
            }
            catch { }
            finally
            {
                m.ReleaseMutex();

            }
        }
    }
}
