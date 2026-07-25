using AspCoreWebApi.Models;
using System.Collections;

namespace AspCoreWebApi.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        Student? GetById (int id);
        void Add(Student student);

        void Update(Student student);

        void Delete(Student student);
        public bool  Save();
    }
}
