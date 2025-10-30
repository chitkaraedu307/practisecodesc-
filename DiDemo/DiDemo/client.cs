using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DiDemo
{          //constructor injection
    internal class client
    {
        IMath ob;
        public client(IMath m)
        {
            ob = m;
        }

        //property injection

        public IMath MyProperty { get; set; }

        //public void SHOW(IMath M)
        //{
        //    M.Add(10, 7);
        //}
        public void SHOW()
        {
            ob.Add(10, 7);
        }
        //
        //public void show()
        //{
        //    MyProperty.Add(10, 5);
        //}

        public void Add()

        {
            ob.Add(10,10);
            
        }
    }

}
