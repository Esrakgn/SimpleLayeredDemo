using SimpleLayeredDemo.Entities.Models;
using SimpleLayeredDemo.Repositories.Contracts;
using SimpleLayeredDemo.Services.Contracts;
using System;
using System.Collections.Generic;

namespace SimpleLayeredDemo.Services
{
    public class StudentManager : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentManager(IStudentRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Student> GetAllStudents()
        {
            return _repository.GetAll();
        }

        public Student? GetStudentById(int id)
        {
            return _repository.GetById(id);
        }

        public Student AddStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
                throw new ArgumentException("Student name is required.");

            if (student.Grade < 0 || student.Grade > 100)
                throw new ArgumentException("Grade must be between 0 and 100.");

            _repository.Add(student);
            return student;
        }
    }
}
