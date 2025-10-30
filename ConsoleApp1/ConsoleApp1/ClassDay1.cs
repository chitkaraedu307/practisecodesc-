using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ClassDay1
    {
        public void greatestofthree()
        {
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());

            if (a > b && a > c)
            {
                Console.WriteLine(a + "is greatest of three");
            }
            else if (b > a && b > c)
            {
                Console.WriteLine(b + "is greatest of three");

            }
            else
            {
                Console.WriteLine(c + "is gratest of three");
            }
        }
        public void empdetails()
        {
            string empname = Console.ReadLine();
            decimal basicsalary = decimal.Parse(Console.ReadLine());
            decimal hra = (basicsalary / 100) * 15;
            decimal da = (basicsalary / 100) * 10;
            decimal gross = basicsalary + da + hra;
            decimal tax = (gross / 100) * 8;
            Console.WriteLine($"{hra},{da},{tax} & {gross},{empname},{basicsalary}");

        }

        public void factorial()
        {
            int a = int.Parse(Console.ReadLine());
            for (int i = a - 1; i > 1; i--)
            {
                a = a * i;
            }
            Console.WriteLine(a);
        }


        public void swapnums()
        {
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            x = x + y;
            y = x - y;
            x = x - y;
            Console.WriteLine($" swapped number x={x} and y={y}");


        }

        public void Stringname()
        {
            String m = Console.ReadLine();
            String s = Console.ReadLine();
            string ms = s + "   " + m;
            Console.WriteLine(ms);

        }
        public void divnums()
        {
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            int reminder = y % x;
            int quotient = y / x;
            Console.WriteLine($"reminder{reminder},quotient{quotient}");

        }
        public void printnames()
        {
            int a = int.Parse(Console.ReadLine());
            String name = Console.ReadLine();
            for (int i = 0; i < a; i++)
            {
                Console.WriteLine(name);
            }
        }
        public void sums()
        {
            int a = 0;
            for(int i = 0; i < 10; i++)
            {
                int x =int.Parse(Console.ReadLine());
                if (x < 0)
                {
                    break;
                }
                else
                {
                    a = a + x;
                }
            }
            Console.WriteLine(a);
        }
    }
}