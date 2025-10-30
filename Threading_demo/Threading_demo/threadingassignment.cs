using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    public class threadingassignment
    {
        public static int counter = 0;
        public void M1()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);


            }
        }
        public void M2()
        {
            for (int i = 6; i <= 10; i++)
            {
                Console.WriteLine(i);

            }
        }
      
      public void threadincrement()
        {

            for (int i = 0; i < 1000; i++)
            {
                lock (this)
                {
                    counter++;
                }
            }

            Console.WriteLine(Thread.CurrentThread.Name + " finished incrementing.");
            

        }

        static EventWaitHandle dorbel = new AutoResetEvent(false);
        public void pw()
        {
            Console.WriteLine("The person will wait\r\nuntil the doorbell rings before entering the house.");
           dorbel.WaitOne();

            Thread.Sleep(1000);
            Console.WriteLine("person proceeds inside.");
           


        }
        public void dorbell()
        {
            Thread.Sleep(1000);
            Console.WriteLine("someone wring dorbell");
            dorbel.Set();
        }
    }
}
