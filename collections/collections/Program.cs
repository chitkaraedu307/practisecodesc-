using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyClassLib;
namespace collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //collection1 ob = new collection1();
            ////ob.Arraylistdemo3();
            ////ob.Hashtabledemo1();
            //ob.Queuedemo();
            //Student s = new Student()
            //{ Name = "Ravi", Age = 21 };
            //s.DisplayDetails();

            //Gendemo<int> gen = new Gendemo<int>();
            //gen.Demo1();
            //gen.Demo2();
            //gen.Demo3();
            //gen.Swap<int>(10,20);
            //gen.Swap(6, 7);

            //demo_on_class_where<product> Gen = new demo_on_class_where<product>();
            //Gen.Add(new product());
            //Gen.Add(new product());

            ////mycalsslib dll file call
            //SimpleClass sc = new SimpleClass();
            //sc.Add(5, 10);
            //sc.Divide(20 , 5);

            //linq
            LinqDemo l=new LinqDemo();
            l.Demo1();
            l.Demo2();
            l.Demo3();
            l.Demo4();

        }
    }
}
