using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Empclass
    {
        public int Empid { get; set; }
        public String EmpFirstname { get; set; }
        public String EmpLastname { get; set; }

        public double Salary { get; set; }

        public int Dept { get; set; }

        public void displayFullName(string EmpFirt,string EmpLast)
        {
            Console.WriteLine($"{EmpFirt}{EmpLast} ");
            
        }

        public void CalculateAnnualSalary(double Salary)
        {
            Console.WriteLine(Salary*12);
            
        }



    }
}
