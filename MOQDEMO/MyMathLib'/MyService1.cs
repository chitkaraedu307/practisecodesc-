
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMathLib
{
   
        public interface Imath
        {
            string add(int x, int y);
            string Multiply(int x, int y);

            
        }

        public class MyService1 : Imath
        {
            public string add(int x, int y)
            {
                int c = x + y;
                return $"the sum is {x + y}";
            }
            public string Multiply(int x, int y)
            {
                return $"The Multiply is {x * y}";
            }

           
        }

    }

