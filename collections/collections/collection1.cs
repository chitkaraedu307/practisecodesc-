using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Net.Http.Headers;

namespace collections
{
    internal class collection1
    {
        public void Arraylistdemo1()
        {
            ArrayList list = new ArrayList();
            list.Add(10);
            list.Add(20);
            list.Add(30);
            list.Add("hi");
            list.Add(10.3);
            list.Add(true);


            //how to add item i in specific positions
            list.Insert(4, "india");
            //how to remove value
            list.Remove(4);
            list.RemoveAt(4);
            list.RemoveRange(1, 2);
            //how to print all values
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            //how to find the count of values
            Console.WriteLine(list.Count);

            //for specific value
            Console.WriteLine(list[3]);

            //what is capacity property
            //no of items that can be stored in arraylist


        }
        public void Arraylistdemo2()
        {
            ArrayList li = new ArrayList();
            Console.WriteLine((li.Capacity));//default capactity is 4 then ,8,16,32
            li.TrimToSize();//remove unused spaced
        }
        public void Arraylistdemo3()
        {
            ArrayList lii = new ArrayList();
            //arraylist in real time
            product pi = new product();
            pi.pid = 1;
            pi.name = "books";
            pi.price = 100;
            lii.Add(pi);
            product pil = new product();
            pil.pid = 2;
            pil.name = "laptop";
            pil.price = 10000;
            lii.Add(pil);

            product pi2 = new product() { pid = 3, name = "pen", price = 10 };
            lii.Add(pi2);
            lii.Add(new product() { pid = 4, name = "eraser", price = 10 });

            foreach(product item in lii)
            {
                Console.WriteLine($"{item.pid} {item.name} {item.price}");
            }

        }
         public void Arraylistdemo4()
        {
            ArrayList li = new ArrayList()
            {
                new product() { pid = 5,name="sharpner",price=5 },
                 new product() { pid = 6,name="scale",price=15 },
                 new product() { pid = 7,name="compass",price=20 }

            };
            foreach (product item in li)
            {
                Console.WriteLine($"{item.pid} {item.name} {item.price}");
            }

        }

        public void Hashtabledemo1()
        {
            Hashtable li = new Hashtable();
            li.Add(10, "india");
            li.Add(20, "uk");
            li.Add(30, "us");
            //how to print specific values
            //Console.WriteLine(li[20]);


            SortedList s = new SortedList(li);
            //how to print all values
            foreach(DictionaryEntry keys  in li)//it used to print in combination with respect to key ,use thsi instead var
            {
                Console.WriteLine(keys.Key +" "+keys.Value);
            }
            

        }
        public void Stackdemo()
        {
            Stack s = new Stack();
            s.Push("www.yt.com");
            s.Push("www.google.com");
            s.Push("www.insta.com");
            s.Push("www.facebook.com");

            foreach(var item in s)
            {
                Console.WriteLine(item);
            }
            s.Pop();
            Console.WriteLine(s.Pop());
            s.Peek();
            Console.WriteLine(s.Peek());

        }
        public void Queuedemo()
        {
            Queue s = new Queue();
            s.Enqueue("bahubali");
            s.Enqueue("bhaladev");
            s.Enqueue("devsena");
            s.Enqueue("shivsena");
            Console.WriteLine(s.Peek());
            s.Dequeue();
            foreach(var item in s)
            {
                Console.WriteLine(item);
            }
        }
    }
}
