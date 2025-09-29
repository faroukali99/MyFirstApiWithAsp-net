using System.ComponentModel.DataAnnotations;

namespace TestWebApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? lastName { get; set; }
    }
}
