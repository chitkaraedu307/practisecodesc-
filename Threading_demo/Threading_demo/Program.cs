

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    internal class Program
    {


        //static EventWaitHandle handle = new AutoResetEvent(false);
        //static EventWaitHandle handle = new ManualResetEvent(false);
      

        //public static void Sayhello(object data)

        //    {

        //        Console.WriteLine("Inside say hello " + data);

        //        handle.WaitOne();  //wait for signal to happen. 

        //        Console.WriteLine(data);

        //    }
        static void Main(string[] args)
        {
            //ThreadDemoclass th = new ThreadDemoclass();
            //Thread t1 = new Thread(th.M1);
            //Thread t2 = new Thread(th.M2);

            //t1.Start();
            //t2.Start();
            ////th.M1();
            ////th.M2();
            ///
            //threadcycle ob = new threadcycle();
            //Thread t = new Thread(ob.Worker);
            //t.Start();

            //threadingpooldemo ob = new threadingpooldemo();
            ////how touse thread pool
            //ThreadPool.QueueUserWorkItem(ob.M1,"hello");
            //ThreadPool.QueueUserWorkItem(ob.M2,"hello ji");
            //Console.ReadKey();

            //ThreadSync ob = new ThreadSync();
            //Thread t1 = new Thread(ob.filehandling);
            //t1.Name = "1st T1";
            //Thread t2 = new Thread(ob.filehandling);
            //t2.Name = "2nd T2";
            //t1.Start();
            //t2.Start();
            //mutexdemo ob = new mutexdemo();
            //ob.Myapp();

            //semaphoredemo ob=new semaphoredemo();
            //ob.run();
            //Console.Read();


            ///////////////--------------assisgnment--------------------------///////////////
            //threadingassignment th = new threadingassignment();
            // Thread t1 = new Thread(th.M1);
            // Thread t2 = new Thread(th.M2);
            // t1.Start();
            // t2.Start();
            // t1.Join();
            // t2.Join();
            // Console.WriteLine("Both task completed");






            /////////q2
            ///
            //threadingassignment t = new threadingassignment();
            //Thread t1 = new Thread(t.M1);
            //Thread t2 = new Thread(t.M2);
            //Console.WriteLine("Before starting thread, IsAlive: " + t1.IsAlive);
            //t1.Start();
            //Console.WriteLine("after starting,IsAlive: " + t1.IsAlive);

            //t1.Join();
            //Console.WriteLine("after finishing,IsAlive: " + t1.IsAlive);

            ///////////////////////q3


            //threadingassignment ob = new threadingassignment();
            //Thread t1 = new Thread(ob.threadincrement);

            //Thread t2 = new Thread(ob.threadincrement);

            //t1.Start();
            //t2.Start();
            //t1.Join();
            //t2.Join();
            //Console.WriteLine(threadingassignment.counter);



            //q4
            //threadingassignment ob = new threadingassignment();
            //Thread t1 = new Thread(ob.pw);
            //Thread t2 = new Thread(ob.dorbell);
            //t1.Start();
            //t2.Start();
            //t1.Join();
            //t2.Join();
            //Console.Read();
            //////////////////////////-----------------tpl-----------------------------///////////////////
            Taskdemo ob = new Taskdemo();
            //ob.Demo2();
            //ob.demo3();
            //ob.demo4();
            //ob.demo5();
            ob.demo6();
            Console.Read();

        }
    }
}
