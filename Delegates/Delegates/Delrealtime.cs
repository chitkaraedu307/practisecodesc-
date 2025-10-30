using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    public delegate bool myrealdel(int x);
    
    internal class Delrealtime
    {
        public void StoreInFile(myrealdel ob ,int[] kapil)
        {
            foreach (int item in kapil)
            {
                if (ob.Invoke(item))
                {
                    Console.WriteLine(item);
                }
            }
        }
    }
}
