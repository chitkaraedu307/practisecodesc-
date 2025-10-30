using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static dpassignn.IStudentRepositorys;
using static dpassignn.Studentrepo;
using static dpassignn.StudentServices;
using Microsoft.Extensions.DependencyInjection;

namespace dpassignn
{
   public class Program
    {

        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            // Register EF DbContext
            services.AddScoped<dpdbEntities>();

            // Register Repository and Service
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<StudentService>();

            var serviceProvider = services.BuildServiceProvider();

            var studentService = serviceProvider.GetService<StudentService>();

            // Add a student
            studentService.AddStudent("Kapil", "kapil@example.com", 21);

            // Update a student
            studentService.UpdateStudent(1, "Kapil X1", "kapilx1@example.com", 22);

            // Delete a student
            //studentService.DeleteStudent(1);

            // Show all students
            studentService.ShowAllStudents();
        }

    }
}
