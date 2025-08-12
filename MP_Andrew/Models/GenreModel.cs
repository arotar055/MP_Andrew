using System.ComponentModel.DataAnnotations;

namespace MP_Andrew.Models
{
    public class GenreModel
    {
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Genre name cannot be empty")]
        [StringLength(200, ErrorMessage = "Genre name is too long (maximum 200 characters)")]
        public string GenreName { get; set; } = string.Empty;
    }
}