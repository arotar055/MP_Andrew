using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MP_Andrew.Models
{
    public class UserModel
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Don't forget to specify your login/nickname")]
        [StringLength(50, ErrorMessage = "Login is too long (max 50 characters)")]
        public string UserNickname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password is too short (min. 6 characters)")]
        public string Password { get; set; } = string.Empty;

        [BindNever]
        [ValidateNever]
        public string Pepper { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specify user role")]
        [Range(1, int.MaxValue, ErrorMessage = "Specify user role")]
        public int RoleId { get; set; }

        [BindNever]
        [ValidateNever]
        public RoleModel? Role { get; set; }
    }
}