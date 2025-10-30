using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    internal class semaphoredemo
    {
        static Semaphore s = new Semaphore(3, 3);
        public void run()
        {
            for (int i = 0; i < 20; i++)
            {
                new Thread(DoSomthing).Start(i);
                Thread.Sleep(1000);
            }
        }
        public static void DoSomthing(object id)
        {
            Console.WriteLine(id +"wants to access semaphore");
            s.WaitOne();
            Console.WriteLine(id+ "Has succeed to access semaphore");
            Thread.Sleep(3000);
            Console.WriteLine(id +"is above to leave semaphore");
            s.Release();


        }
    }
}
