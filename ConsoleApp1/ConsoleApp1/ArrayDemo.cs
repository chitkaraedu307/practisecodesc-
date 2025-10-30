using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ArrayDemo
    {
        //public void demo1()
        //{
        //    int[] ar = { 10, 20, 30, 40, 50 };
        //    Console.WriteLine(ar[2]);
        //    foreach (int i in ar)
        //    {
        //        Console.WriteLine(i);
        //    }
        //}
        public void Demo2()
        {
            int[,] ar =
            {
                {1,2,3,4 },
                {6,7,8,9},
                {11,12,13,14},
            };
            for (int i = 0; i < ar.GetLength(0); i++)
            {
                
                for( int j=0; j < ar.GetLength(1); j++)
                {
                    Console.WriteLine(ar[i,j]);
                }
            }
        }

        public void Demo3 (){
            //jagged arrays
            int[][]ar =new  int[5][];//rows are fixed columns are not fixed
            ar[0] = new int[3] { 1, 2, 3 };
            ar[1] = new int[5] { 10,20,30,40,50};
            ar[2] = new int[1] { 100};
            ar[3] = new int[4] { 11,12,13,14};
            ar[4] = new int[] { };
            

            //for (int i = 0; i < ar.Length; i++)
            //{
            //    Console.Write("Row " + i + ": ");
            //    foreach (int num in ar[i])
            //        Console.Write(num + " ");
            //    Console.WriteLine();
            //}

            foreach (var item in ar)
            {
                foreach(var i in item)
                {
                    Console.Write(i + ""); Console.WriteLine();
                }
            }


        }
    }
}
