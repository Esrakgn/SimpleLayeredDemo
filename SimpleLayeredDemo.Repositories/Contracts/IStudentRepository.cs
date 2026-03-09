using System;
using System.Collections.Generic;
using System.Text;
using SimpleLayeredDemo.Entities.Models;
using System.Collections.Generic;

namespace SimpleLayeredDemo.Repositories.Contracts
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        void Add(Student student);
    }
}
//repostorynin neler yapabileceğini tanımladık
