using System.ComponentModel.DataAnnotations;

namespace waves_project.Models
{
    public class Email
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; }    
    }
}
