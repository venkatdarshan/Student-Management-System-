using System.ComponentModel.DataAnnotations;

namespace webapidemo.Models
{
    public class Login
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [RegularExpression(
            @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
            ErrorMessage = "Password must contain at least 8 characters, one letter, one number and one special character."
        )]
        public string Password { get; set; }
    }
}