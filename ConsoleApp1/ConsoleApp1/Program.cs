using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    Console.WriteLine("hello world");
            //    Class1 ob = new Class1();
            //    ob.Addition(10, 20);
            //    Class2 fb = new Class2();
            //    fb.Sub(40, 10);
            //    Console.Read();
            //ClassDay1 fb = new ClassDay1();
            //fb.greatestofthree();

            //fb.empdetails();
            //fb.factorial();
            //fb.sum();
            //fb.Stringname();

            //fb.printnames();
            //        do
            //        {
            //            Console.Write("Enter your choice (1-8): ");
            //            int options = int.Parse(Console.ReadLine());
            //            switch (options)
            //            {
            //                case 1:
            //                    fb.greatestofthree();
            //                    break;
            //                case 2:
            //                    fb.empdetails();
            //                    break;
            //                case 3:
            //                    fb.factorial();
            //                    break;
            //                case 4:
            //                    fb.sums();
            //                    break;
            //                case 5:
            //                    fb.swapnums();
            //                    break;
            //                case 6:
            //                    fb.Stringname();
            //                    break;
            //                case 7:
            //                    fb.divnums();
            //                    break;
            //                case 8:
            //                    fb.printnames();

            //                        break;
            //                default:
            //                    Console.WriteLine("you have enterd invalid number");

            //                    break;
            //            }
            //            Console.WriteLine("do you wanna continue y or n");
            //            char c = Console.ReadLine().ToUpper()[0];
            //            if (c == 'N')
            //                break;

            //        }
            //        while (true);
            //        }
            //}
            Assisgnment a = new Assisgnment();

            //a.CommonValues();
            //a.even();
            //a.contain();
            //a.upper();
            //a.arr();
            //a.getdata();
            //a.str();

            Empclass b = new Empclass();

          // b.Empid=Console.ReadLine();
          //b.EmpFirstname=Console.ReadLine();
          //b.EmpLastname=Console.ReadLine();
          //  b.Salary=Console.ReadLine();
          //      b.Dept=Console.ReadLine();
            //b.displayFullName("Kapil","Dahiya");
            //b.CalculateAnnualSalary(200000);
            Student s = new Student
            {
                Studentid = 1,
                StudentName = "Kapil",
                Marks=500

            };
            s.GetDetails();




        }






    }
}


        
   
