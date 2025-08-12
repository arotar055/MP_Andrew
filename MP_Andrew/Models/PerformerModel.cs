using System.ComponentModel.DataAnnotations;

namespace MP_Andrew.Models
{
    public class PerformerModel
    {
        public int PerformerId { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(200, ErrorMessage = "Last name is too long (max 200 characters)")]
        public string LastName { get; set; } = "Unknown";

        [Required(ErrorMessage = "Name is required")]
        [StringLength(200, ErrorMessage = "Name is too long (max 200 characters)")]
        public string FirstName { get; set; } = "Anonymous";
        public string FullName => $"{FirstName} {LastName}";
    }
}