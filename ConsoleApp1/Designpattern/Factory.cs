using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Designpattern
{
    interface IVehical
    {
        void showDetails();
    }
    internal class Car : IVehical
    {
        public void showDetails()
        {
            string[] st = { "Maruti", "Toyota", "Hundai" };
            foreach (string s in st)
            {
                Console.WriteLine(s);
            }
        }
    }
    internal class Bike : IVehical
    {
        public void showDetails()
        {
            string[] st = { "Hero", "Bajaj", "yamaha" };
            foreach (string s in st)
            {
                Console.WriteLine(s);
            }
        }
    }
    internal class Truck : IVehical
    {
        public void showDetails()
        {
            string[] st = { "Ashok", "Tata", "Bharat Benz" };
            foreach (string s in st)
            {
                Console.WriteLine(s);
            }
        }
    }
    class Factory
    {
        public IVehical GetVehical(int x)
        {
            if (x == 1)
                return new Car();
            else if (x == 2)
                return new Bike();
            else if(x==3) return new Truck();
            else
                return null;
        }

    }
}
