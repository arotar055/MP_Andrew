using System.ComponentModel.DataAnnotations;

namespace MP_Andrew.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Login cannot be empty")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "You have not entered a password, please enter it")]
        public string Password { get; set; } = string.Empty;
    }
}