using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleLayeredDemo.Entities.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Grade { get; set; }
    }
}
