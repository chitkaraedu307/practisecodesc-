using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{  

    //how to create singleton
    //1.create private constructor
    //2. stop inheritance by sealed class because in singleton we have to stop creating more than one obj


    internal sealed class Singleton
    {

       static Singleton obj ;//null by deafult
        private  Singleton() { }

        public static Singleton GetInstance()
        {
            if (obj == null)
            {
                obj = new Singleton();
            }
            return obj;

        }
        public void MyDbMethod()
        {
            Console.WriteLine("Db called ...");
        }


    }
}
