using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MP_Andrew.Models
{
    public class SongModel
    {
        public int SongId { get; set; }

        [Required(ErrorMessage = "Specify the release (ReleaseId)")]
        public int ReleaseId { get; set; }

        [Required(ErrorMessage = "Specify the name of the song")]
        public string Title { get; set; } = string.Empty;

        [BindNever]
        public string FilePath { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please indicate which user uploaded the song")]
        public int UploadedByUserId { get; set; }

        [BindNever]
        public ReleaseModel? Release { get; set; }

        [BindNever]
        public UserModel? UploadedByUser { get; set; }

        public virtual ICollection<CommentModel>? Comments { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "You must select an audio file")]
        public IFormFile? AudioFile { get; set; }
    }
}