using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NnitDemo
{
    internal class MyMath
    {
        public int Add(int x , int y)
        {
            return x + y;
        }
        public int Multiply(int x, int y)
        {
            return x * y;
        }
        public int Divide(int x, int y)
        {
            try
            {
                return x /y;
            }
          
           catch(Exception e)
            {
                throw new DivideByZeroException("u r trying to divide by zero");
            }
           
               
           
        }

    }
}
