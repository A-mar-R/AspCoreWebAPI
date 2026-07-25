using AspCoreWebApi.Models;

namespace AspCoreWebApi.Repositories
{
    public static class StudentData
    {
        public static List<Student> Students { get; set; } = new List<Student>()
        {
            new Student
            {
                Id = 1,
                Name = "Amar",
                LastName = "Jadhav",
                Age = 23,
                Email = "amarjadhav@gmail.com",
                Password = "Amar9022@"
            },
            new Student
            {
                Id = 2,
                Name = "Parth",
                LastName = "Jadhav",
                Age = 23,
                Email = "parthjadhav@gmail.com",
                Password = "Parth9022@"
            },
            new Student
            {
                Id = 3,
                Name = "Yash",
                LastName = "Jadhav",
                Age = 23,
                Email = "yashjadhav@gmail.com",
                Password = "Yash9022@"
            },
        };
    }
}
