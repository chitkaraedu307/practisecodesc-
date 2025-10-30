using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Threading_demo
{
    internal class Taskdemo
    {
        public void myMethod()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("MyMethod Called");
                Thread.Sleep(1000);
            }
        }
        public void Demo1()
        {
            //how to create a task
            Task t1 = new Task(myMethod);
            t1.Start();
        }
        public void Demo2()
        {
            //you can also create task using run method
            //with this you are not forced to create method
            //you can use like this as inline
            Task t1 = Task.Run(() => //insert to db logic goes here
               {
                   for (int i = 0; i < 10; i++)
                   {
                       Console.WriteLine("Demo2 1st Task Called");
                       Thread.Sleep(1000);
                   }
               });
            Task t2 = Task.Run(() => //updating to db goes here
              {
                  for (int i = 0; i < 10; i++)
                  {
                      Console.WriteLine("Demo2 2nd Task Called");
                      Thread.Sleep(1000);
                  }
              });

            //Task.WaitAll(t1, t2);//work same as join in threading ,wait until both task are completed
            //Task.WaitAny(t1, t2);//if any one completed it will display cw
            Task.WhenAll(t1, t2);//reamaining code will continue executing code
            Console.WriteLine("Both task Completed Succesfully");
        }
        public void demo3()
        {
            Task t1 = Task.Run(() => //insert to db logic goes here
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("Demo2 1st Task Called");
                    Thread.Sleep(1000);
                }
            });
            t1.Wait();
            Task t2 = Task.Run(() => //updating to db goes here
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("Demo2 2nd Task Called");
                    Thread.Sleep(1000);
                }
            });

        }
        public void demo4()
        {
            Task t1 = Task.Run(() => //inserting to db logic goes here
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("Method 1 Called");
                    Thread.Sleep(1000);
                }
            }).ContinueWith((x) =>
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine("continue called");
                    Thread.Sleep(1000);
                }

            });

        }
        public void demo5()
        {
            //how to cancel a task
            CancellationTokenSource c = new CancellationTokenSource();
            //u can cancel the task using timer
            //u can cancel task using cancel method
            c.CancelAfter(10000);
            Task t1 = Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i < 20; i++)
                    {
                        if (i == 5) c.Cancel();
                        if (c.IsCancellationRequested)
                        {
                            throw new TaskCanceledException("task has been canceled");
                        }
                        Console.WriteLine("task running . . . ");
                        Thread.Sleep(2000);

                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);



                }
            });
        }


        public void demo6()
        {
            //for simple scenario use task.run or start method
            //simple logic (not long running)
            //what if logic is long running -bcz we are using thread pool class
            //the task schedular checks if it is possibel to use threadpool  to do the job or not
            //if it is not possible it will create separate dedicated thraed for the job
            //parent task
            Task t1 = Task.Factory.StartNew(() =>
            {
                Console.WriteLine("parent task started");
                //child task

                Task.Factory.StartNew(() =>
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Console.WriteLine("child-1 executing");
                        Thread.Sleep(1000);
                    }
                }, TaskCreationOptions.AttachedToParent);
                Task.Factory.StartNew(() =>
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Console.WriteLine("child-2 executing");
                        Thread.Sleep(1000);
                    }
                }, TaskCreationOptions.AttachedToParent);
            }, TaskCreationOptions.DenyChildAttach);
            t1.Wait();
            Console.WriteLine("parent task completed successfully");



        }
    }
}



