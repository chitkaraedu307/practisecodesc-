using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace collections
{//t can be used globally so every method can use it
    //use generic class when u are working with crud operations
   interface myinter<t>{
        void swap(t a, t b);
    }
    // internal class Gendemo<t> :myinter<t>
    //use struct if you want specific datatype otherwise it will take all datatype
    //otherwise use class
    internal class Gendemo<t> : myinter<t> where t: struct
    {
        public void Demo1()
        {
            List<string> li = new List<string>();
            li.Add("Moyan");
            li.Add("Nidhi");
            li.Add("Ayushi");
            foreach (var item in li)
            {
                Console.WriteLine(item);
            }
        }
        public void Demo2()
        {
            Dictionary<int, string> dc = new Dictionary<int, string>();
            dc.Add(10, "raj");
            dc.Add(12, "chakuu");
            foreach (var item in dc)
            {
                Console.WriteLine(item.Key + ":" + item.Value);

            }
        }
        public void Demo3()
        {
            List<product> li = new List<product>();
            li.Add(new product() { pid = 1, name = "mouse1", price = 2000 });
            foreach (product item in li)
            {
                Console.WriteLine($"{item.pid} {item.name} {item.price}");
            }
        }
        //it can swap any data type just pass it in program call
        public void Swap<t>(t a, t b)
        {
            t c = a;
            a = b;
            b = c;
            Console.WriteLine(a);
            Console.WriteLine(b);


            {

            }
        }

        public void swap(t a, t b)
        {
            throw new NotImplementedException();
        }
    }
    public class demo_on_class_where<T> where T : class
    {
        List<T> li = new List<T>();
        public void Add(T a)
        {
            li.Add(a);
        }

        public void Remove(T a)
        {
            li.Remove(a);
        }
    }

}

