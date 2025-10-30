using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{

    
    internal class Program
    {
        static void Main(string[] args)
        {
            //Delegates ob1 = new Delegates();
            //ob1.show(2);


            //MultiClassDemo ob = new MultiClassDemo();
            //ob.show();
            //Delrealtime ob = new Delrealtime();
            //int[] k = {10,20,30,40,50,60};
            
            
            //ob.StoreInFile((x) =>x> 20 && x < 50, k);


            serdemo ob = new serdemo();
            //  ob.serialiazation();
            //ob.deserializfromxml();
            //ob.serializemptoxml();
            //ob.deserializempfromxml();
            ob.serializetojson();



        }
    }
}
