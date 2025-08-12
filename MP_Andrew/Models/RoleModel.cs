namespace MP_Andrew.Models
{
    using System.ComponentModel.DataAnnotations;

    public class RoleModel
    {
        [Required(ErrorMessage = "Role name cannot be empty")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role name cannot be empty")]
        [StringLength(50, ErrorMessage = "Role name too long (max 50 characters)")]
        public string RoleTitle { get; set; } = "Unknown";
    }
}