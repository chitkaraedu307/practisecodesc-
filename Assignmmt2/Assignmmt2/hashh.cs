using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignmmt2
{
    internal class hashh
    {
        public void countrynames()
        {
            Hashtable li = new Hashtable();
            li.Add(1, "india");
            li.Add(2, "Russia");
            li.Add(3, "portugal");
            li.Add(4, "crech republic");
            Console.WriteLine("please enter the key");
            int f = int.Parse(Console.ReadLine());
            if (li.ContainsKey(f))
            {
                Console.WriteLine(li[f]);
            }
            else
            {
                Console.WriteLine("does not contain this data");

            }

        }
    }
}
