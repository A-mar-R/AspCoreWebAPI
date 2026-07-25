using AspCoreWebApi.Models;
using AspCoreWebApi.Repositories.Interfaces;
using System.Collections;

namespace AspCoreWebApi.Repositories.Implementation
{
    public class StudentRepository : IStudentRepository
    {

        public IEnumerable<Student> GetAll()
        {
            return StudentData.Students;
        }

        public Student?  GetById(int id)
        {
            return StudentData.Students.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Student student)
        {
            StudentData.Students.Add(student);
        }

        public void Update(Student student)
        {
           
        }

        public void Delete(Student student)
        {
            StudentData.Students.Remove(student);
        }
     
        public bool Save()
        {
            return true;
        }

    }
}
