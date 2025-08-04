using System.ComponentModel.DataAnnotations;

namespace UMS.Auth.Application.Request
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8)]
        [MaxLength(100)]
        public string Password { get; set; }
    }
}
