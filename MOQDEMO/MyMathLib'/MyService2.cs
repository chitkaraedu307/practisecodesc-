using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMathLib
{
  
        public interface Imath1
        {
            string add1(int x, int y);
            string Multiply1(int x, int y);


        }

        public class MyService2 : Imath1
        {
            public string add1(int x, int y)
            {
                int c = x + y;
                return $"the sum is {x + y}";
            }
            public string Multiply1(int x, int y)
            {
                return $"The Multiply is {x * y}";
            }


        }
    }

