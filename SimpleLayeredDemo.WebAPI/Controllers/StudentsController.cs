using Microsoft.AspNetCore.Mvc;
using SimpleLayeredDemo.Entities.Models;
using SimpleLayeredDemo.Services.Contracts;
using System;

namespace SimpleLayeredDemo.WebAPI.Controllers
    //test
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _service.GetAllStudents();
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetStudentById(id);

            if (student is null)
                return NotFound($"Student with id {id} was not found.");

            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Student student)
        {
            try
            {
                var createdStudent = _service.AddStudent(student);
                return CreatedAtAction(nameof(GetById), new { id = createdStudent.Id }, createdStudent);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
