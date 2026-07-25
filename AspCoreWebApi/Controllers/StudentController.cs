using AspCoreWebApi.DTOs;
using AspCoreWebApi.Models;
using AspCoreWebApi.Repositories;
using AspCoreWebApi.Repositories.Implementation;
using AspCoreWebApi.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace AspCoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this.studentRepository = studentRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<StudentReadDTO>> GetAllStudents()
        {
            var student = studentRepository.GetAll();

            var studentDTO = student.Select(x => new StudentReadDTO
            {
                Id = x.Id,
                Name = x.Name,
                LastName = x.LastName,
                Age = x.Age,
                Email = x.Email
            });

            return Ok(studentDTO);
        }
        [HttpGet("{id}",Name = "GetStudentById")]
        public ActionResult<StudentReadDTO> GetStudentById(int id)
        {
            var student = studentRepository.GetById(id);
            
            if(student == null)
                return NotFound();

            var dto = new StudentReadDTO
            {
                Id = student.Id,
                Name = student.Name,
                LastName = student.LastName,
                Age = student.Age,
                Email = student.Email,
            };
            return Ok(dto);
        }
        [HttpPost]
        public ActionResult<StudentReadDTO> CreateStudent(StudentCreateDTO dto)
        {
            int newId = StudentData.Students.Max(x => x.Id) + 1;

            var student = new Student
            {
                Id = newId,
                Name = dto.Name,
                LastName = dto.LastName,
                Age = dto.Age,
                Email = dto.Email,
                Password = dto.Password
            };
            studentRepository.Add(student);
            studentRepository.Save();

            var result = new StudentReadDTO
            {
                Id = student.Id,
                Name = student.Name,
                LastName = student.LastName,
                Age = student.Age,
                Email = student.Email
            };
            return CreatedAtRoute("GetStudentById", new { id = newId }, result);
        }
        [HttpPut("StudentInfo/{id:int}")]
        public IActionResult UpdateStudent(int id,StudentUpdateDTO dto)
        {
            var student = studentRepository.GetById(id);

            if (student == null)
                return NotFound();

            student.Name = dto.Name;
            student.LastName = dto.LastName;
            student.Age = dto.Age;
            student.Email = dto.Email;

            studentRepository.Update(student);
            studentRepository.Save();

            return NoContent();
        }
        [HttpPut("StudentPassword/{id:int}")]
        public IActionResult UpdateStudentPassword(int id,StudentPasswordUpdateDTO dto)
        {
            var student = studentRepository.GetById(id);

            if (student == null)
                return NotFound($"Student with id {id} not found.");

            if (dto.OldPassword != student.Password)
                return BadRequest("Old password is incorrect.");

            if (dto.OldPassword == dto.NewPassword)
                return BadRequest("New password cannot be the same as the old password.");

            if (dto.NewPassword != dto.ConfirmPassword)
                return BadRequest("New password and confirm password do not match.");

            // Update the password
            student.Password = dto.NewPassword;

            studentRepository.Update(student);
            studentRepository.Save();

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = studentRepository.GetById(id);

            if (student == null)
                return NotFound();

            studentRepository.Delete(student);

            return NoContent();
        }
    }
}
