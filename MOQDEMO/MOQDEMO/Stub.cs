using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOQDEMO
{
    internal class Stub : Imath
    {
        public string add(int x, int y)
        {
            return "the sum is 30";
        }

        public string Multiply(int x, int y)
        {
            return $"The Multiply is{x * y}";
        }

        public int Data { get; set; }

        public event EventHandler Myevent;
    }

}
