using System.ComponentModel.DataAnnotations;

namespace MP_Andrew.Models
{
    public class CommentModel
    {
        public int CommentId { get; set; }
        public int SongId { get; set; }
        public int UserId { get; set; }

        [Required(ErrorMessage = "Comment text is required")]
        public string CommentText { get; set; } = string.Empty;
        public DateTime CommentDate { get; set; }
        public SongModel? Song { get; set; }
        public UserModel? User { get; set; }
    }
}