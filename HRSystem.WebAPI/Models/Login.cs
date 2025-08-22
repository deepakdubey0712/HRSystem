using System.ComponentModel.DataAnnotations;

namespace HRSystem.WebAPI.Models
{
    public class Login
    {
        [Required]
        public string? Username { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
