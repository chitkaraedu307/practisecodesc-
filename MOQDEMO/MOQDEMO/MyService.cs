using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOQDEMO
{
    public interface Imath
    {
        string add(int x, int y);
        string Multiply(int x, int y);

        public int Data { get; set; }
        public event EventHandler Myevent;
    }

public class MyService : Imath
    {
        public string add(int x, int y)
        {
            int c = x + y;
            return $"the sum is {x + y}";
        }
        public string Multiply(int x, int y)
        {
            return $"The Multiply is{x * y}";
        }

        public int Data { get; set; } = 100;

        public event EventHandler Myevent;
    }
}
