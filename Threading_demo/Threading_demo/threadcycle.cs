using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Threading_demo
{
    internal class threadcycle
    {
        public void Worker() {
            Thread t1 = new Thread(infinite);

            for (int i = 0; i < 30; i++) {
                Console.WriteLine("worker started");
                if (i == 5)
                {
                    t1.Start();
                    Console.WriteLine("infinite started");
                }
                if (i == 10)
                {
                    t1.Suspend();
                    Console.WriteLine(" infinite suspended");
                }
                if (i == 20)
                {
                    t1.Resume();
                    Console.WriteLine("infinite resumed");
                }
                if (i == 25) {
                    t1.Abort();
                    Thread.CurrentThread.Abort();
                    Console.WriteLine("infinite aborted");

                }
                Thread.Sleep(1000);
            }
        }
            




        public void infinite()
        {
            while (true) {
                Console.WriteLine("pause meeeeeeeee!!!!!!");
                    Thread.Sleep(1000);
            }

        }
    }
}


