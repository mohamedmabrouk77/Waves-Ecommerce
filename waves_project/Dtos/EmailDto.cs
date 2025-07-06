using System.ComponentModel.DataAnnotations;

namespace waves_project.Dtos
{
    public class EmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
