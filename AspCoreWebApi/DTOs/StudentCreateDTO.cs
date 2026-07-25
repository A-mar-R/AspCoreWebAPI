using System.ComponentModel.DataAnnotations;

namespace AspCoreWebApi.DTOs
{
    public class StudentCreateDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [Range(10, 100, ErrorMessage = "Age must be between 10 and 100")]
        public int Age { get; set; }

        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        [Compare("Password")]
        public string ConfirmPassword {  get; set; } = string.Empty;
    }
}
