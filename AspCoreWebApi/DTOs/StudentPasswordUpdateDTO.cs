using System.ComponentModel.DataAnnotations;

namespace AspCoreWebApi.DTOs
{
    public class StudentPasswordUpdateDTO
    {
        [Required]
        [MinLength(6)]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
        [Required]
        [MinLength(6)]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
