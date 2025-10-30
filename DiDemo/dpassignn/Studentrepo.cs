using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static dpassignn.IStudentRepositorys;

namespace dpassignn
{
    public class Studentrepo
    {
        public class StudentRepository : IStudentRepository
        {
            private readonly dpdbEntities _context;

            public StudentRepository(dpdbEntities context)
            {
                _context = context;
            }

            public void AddStudent(Student student)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
            }

            public List<Student> GetAllStudents()
            {
                return _context.Students.ToList();
            }

            public Student GetStudentById(int id)
            {
                return _context.Students.Find(id);
            }

            public void UpdateStudent(Student student)
            {
                var existing = _context.Students.Find(student.StudentId);
                if (existing != null)
                {
                    existing.Name = student.Name;
                    existing.Email = student.Email;
                    existing.Age = student.Age;
                    _context.SaveChanges();
                }
            }

            public void DeleteStudent(int id)
            {
                var student = _context.Students.Find(id);
                if (student != null)
                {
                    _context.Students.Remove(student);
                    _context.SaveChanges();
                }
            }
        }

    }
}
