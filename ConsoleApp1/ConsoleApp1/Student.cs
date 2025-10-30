using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Student
    {
        public int Studentid { get; set; }
        public string StudentName { get; set; }
        public int Marks { get; set; }

        public void GetDetails()
        {
            Console.WriteLine(Studentid);
            Console.WriteLine(StudentName);
            Console.WriteLine(Marks);
            Marks = Marks / 8;
            if (Marks > 60) { Console.WriteLine("First class"); }
            else if (Marks < 60 && Marks > 50) { Console.WriteLine("Second Line"); }
            else
            {
                Console.WriteLine("Fail");
            }
        }
    }
}

