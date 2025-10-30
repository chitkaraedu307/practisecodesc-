using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiDemo
{
   public interface IMath
       
    {
     void Add(int x, int y);
    }
    class Servicecls : IMath
    {
        public void Add(int x, int y)
        {
            Console.WriteLine($"print { x + y}");

        }
    }
}
