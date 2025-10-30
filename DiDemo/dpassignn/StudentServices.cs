using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static dpassignn.IStudentRepositorys;

namespace dpassignn
{
    public class StudentServices
    {

        public class StudentService
        {
            private readonly IStudentRepository _repository;

            public StudentService(IStudentRepository repository)
            {
                _repository = repository;
            }

            public void AddStudent(string name, string email, int age)
            {
                var student = new Student { Name = name, Email = email, Age = age };
                _repository.AddStudent(student);
            }

            public void ShowAllStudents()
            {
                var students = _repository.GetAllStudents();
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.StudentId}, Name: {student.Name}, Email: {student.Email}, Age: {student.Age}");
                }
            }

            public void UpdateStudent(int id, string name, string email, int age)
            {
                var student = new Student { StudentId = id, Name = name, Email = email, Age = age };
                _repository.UpdateStudent(student);
            }

            public void DeleteStudent(int id)
            {
                _repository.DeleteStudent(id);
            }
        }
    }
}
