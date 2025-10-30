using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClassLib
{
    public class SimpleClass
    {
        public void Add(int a, int b) {
            Console.WriteLine($"the sum is {a+b}");
        }
        public void Divide(int a, int b) {
            Console.WriteLine($"division is {a/b}");
        }

    }
    
}
