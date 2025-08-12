using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface ICommentRepository
    {
        Task<List<CommentModel>> GetAllComments();
        Task<CommentModel?> GetCommentById(int id);
        Task CreateComment(CommentModel comment);
        void UpdateComment(CommentModel comment);
        Task DeleteComment(int id);
    }
}