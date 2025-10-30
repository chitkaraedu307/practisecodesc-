using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Class2
    {
        public void Sub(int a, int b)
        {
            int f = a - b;
            // Console.WriteLine("the sub of " + a + "  and " + b + "  is " + f);
            //Console.WriteLine($"the sub of {a}  and {b} is {f}");
            Console.WriteLine("the sub of {0}  and {1} is {2}" ,a,b,f);
        }

    }
}
