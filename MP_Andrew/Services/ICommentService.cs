using MP_Andrew.Models;

namespace MP_Andrew.Services
{
    public interface ICommentService
    {
        Task CreateComment(CommentModel comment);
        Task<CommentModel?> GetCommentById(int id);
        Task<List<CommentModel>> GetAllComments();
        Task DeleteComment(int id);
    }
}