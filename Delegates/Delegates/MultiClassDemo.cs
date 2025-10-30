using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    internal class MultiClassDemo
    {
        public delegate void multidel();
        public void m1()
        {
            Console.WriteLine("m1 called");


        }
        public void m2()
        {
            Console.WriteLine("m2 called");


        }
        public void  m3() {
            Console.WriteLine(" m3 called");
        }

        public void show()
        {
            multidel ob = m1;
            ob += m2;
            ob += m3;
            ob -= m2;//m2 is revoked
            ob.Invoke();//m1 nad m3 will be called
        }
    }
}
