
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;

namespace codefirstframework
{
 public class assigncrud
    {
        Model1 dc = new Model1();

        public void SeedData()
        {
            try
            {
                // Add Departments
                var dept1 = new Department
                {
                    DeptID = 1,
                    DepartementName = "Finance",
                    Manager = "Alice"
                };

                var dept2 = new Department
                {
                    DeptID = 2,
                    DepartementName = "HR",
                    Manager = "Bob"
                };

                dc.Departments.Add(dept1);
                dc.Departments.Add(dept2);
                dc.SaveChanges();

                // Add Employees
                var emp1 = new Employee
                {
                    EmpID = "E001",
                    EmpName = "John",
                    DeptID = 1,
                    Salary = 80000,
                    DOB = new DateTime(1990, 5, 15)
                };

                var emp2 = new Employee
                {
                    EmpID = "E002",
                    EmpName = "Emma",
                    DeptID = 2,
                    Salary = 95000,
                    DOB = new DateTime(1988, 11, 23)
                };

                var emp3 = new Employee
                {
                    EmpID = "E003",
                    EmpName = "David",
                    DeptID = 1,
                    Salary = 120000,
                    DOB = new DateTime(1992, 3, 10)
                };

                dc.Employees.Add(emp1);
                dc.Employees.Add(emp2);
                dc.Employees.Add(emp3);
                dc.SaveChanges();

                Console.WriteLine("Sample Departments and Employees Added ....");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while seeding data: " + ex.Message);
            }
        }
    }
}
