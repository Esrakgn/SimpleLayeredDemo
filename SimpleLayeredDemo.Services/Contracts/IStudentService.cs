using System;
using System.Collections.Generic;
using System.Text;
using SimpleLayeredDemo.Entities.Models;
using System.Collections.Generic;

namespace SimpleLayeredDemo.Services.Contracts
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();
        Student? GetStudentById(int id);
        Student AddStudent(Student student);
    }
}
//service katmanının yapacağı işleri tanımladık
//controller katmanında bu servis katmanını kullanarak işlemler yapacağız