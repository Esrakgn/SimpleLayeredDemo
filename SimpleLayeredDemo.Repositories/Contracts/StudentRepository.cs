using System;
using SimpleLayeredDemo.Entities.Models;
using SimpleLayeredDemo.Repositories.Contracts;
using System.Collections.Generic;

namespace SimpleLayeredDemo.Repositories.Contracts
{
    public class StudentRepository : IStudentRepository
    {
        private static readonly List<Student> _students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Grade = 85 },
            new Student { Id = 2, Name = "Bob", Grade = 90 },
        };

        public IEnumerable<Student> GetAll()
        {
            return _students;
        }

        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public void Add(Student student)
        {
            student.Id = _students.Max(s => s.Id) + 1; // ID atama yöntemi
            _students.Add(student);
        }


    }
}
