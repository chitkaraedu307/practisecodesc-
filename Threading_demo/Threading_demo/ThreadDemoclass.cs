using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    internal class ThreadDemoclass
    {
        public void M1()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("M1 is called");
                Thread.Sleep(1000);

            }
        }
        public void M2()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("M2 is called");
                Thread.Sleep(1000);

            }
        }
    }
}
