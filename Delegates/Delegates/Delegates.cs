using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    
    internal class Delegates
    {
        public delegate void Delegate_demo(int a);
        //    public void even(int a)
        //{
        //    Console.WriteLine("Even");
        //}
        public void odd(int a)
        {
            Console.WriteLine("odddd");
        }
        public void show(int x)
        { 
            Delegate_demo ob1;
            if (x % 2 == 0)
            {
                //ob1 = new Delegate_demo(printinfo);
                //ob1 = delegate (int a)
               
                 ob1 = (int a )=>   Console.WriteLine("Even number " + a);

                
             }
            else { ob1 = new Delegate_demo(odd);
            }

                ob1.Invoke(x);

            }
        }
    }


