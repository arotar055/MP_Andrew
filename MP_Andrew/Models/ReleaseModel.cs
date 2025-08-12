using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MP_Andrew.Models
{
    public class ReleaseModel
    {
        public int ReleaseId { get; set; }

        [Required(ErrorMessage = "Select an artist")]
        public int PerformerId { get; set; }

        [Required(ErrorMessage = "Select genre")]
        public int GenreId { get; set; }

        [Required(ErrorMessage = "Please provide a release title")]
        public string ReleaseTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Specify the release date")]
        public DateTime? ReleaseDate { get; set; }

        public string? CoverImagePath { get; set; }

        public PerformerModel? Performer { get; set; }
        public GenreModel? Genre { get; set; }
        public virtual ICollection<SongModel>? Songs { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Select cover")]
        public IFormFile? CoverFile { get; set; }
    }
}