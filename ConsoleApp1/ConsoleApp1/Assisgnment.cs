using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Assisgnment
    {
        public void CommonValues()
        {
            int[] TeamA = { 45, 78, 45, 34, 65, 89 };
            int[] TeamB = { 78, 4, 8, 9, 65, 3, 7, 34 };
            for (int i = 0; i < TeamA.Length; i++)
            {
                for (int j = 0; j < TeamB.Length; j++)
                {
                    if (TeamA[i] == TeamB[j])
                    {
                        Console.WriteLine(TeamA[i]);
                    }


                }

            }
        }

        public void even()
        {
            int[] a = { 10, 11, 12, 13, 14, 15, 16 };
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0) {
                    Console.WriteLine(a[i]);
                }
            }

        }

        public void upper()
        {
            string[] s = { "india", "canada", "uk", "us" };
            for (int i = 0; i < s.Length; i++)
            {
                Console.WriteLine(s[i].ToUpper());
            }
        }

        public void contain()
        {
            string[] s = { "india", "canada", "uk", "us" };
            foreach (string s2 in s)
            {
                if (s2.Contains("a"))
                {
                    Console.WriteLine(s2);
                }
            }
        }

        public void arr()
        {
            int[,] ar = new int[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    ar[i, j] = int.Parse(Console.ReadLine());
                }

            }
            int a = 0;

            for (int i = 0; i < 3; i++)
            {
                a = a + ar[i, 0];

            }
            Console.WriteLine(a);
        }

        public void getdata()
        {
            Object[] myObjects = new Object[5];
            myObjects[0] = "hello";
            myObjects[1] = 123;
            myObjects[2] = 123.4;
            myObjects[3] = null;
            myObjects[4] = "CGI";
            foreach (Object obj in myObjects)
            {
                if (obj is String)
                {
                    Console.WriteLine(obj);
                }
            }

        }


    
    public void str()
        {
            String[] st = {"Srilanka","Singapore","India","Swedan","Canada"};
            foreach (String s in st)
            {
                if(s.Length >7 && s.StartsWith("S"))
                {
                    Console.WriteLine(s.ToUpper());

                }
            }

        }
    }
}


