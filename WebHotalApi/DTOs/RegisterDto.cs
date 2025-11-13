using System.ComponentModel.DataAnnotations;

namespace WebHotalApi.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
