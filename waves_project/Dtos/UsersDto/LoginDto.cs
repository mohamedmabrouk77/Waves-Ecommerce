using System.ComponentModel.DataAnnotations;

namespace waves_project.Dtos.UsersDto
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
