using System.ComponentModel.DataAnnotations;

namespace MP_Andrew.Models
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "Please enter your login")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your password")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare("Password", ErrorMessage = "The passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}