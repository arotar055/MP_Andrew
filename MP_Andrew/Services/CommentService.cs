using MP_Andrew.Models;
using MP_Andrew.Repositories;

namespace MP_Andrew.Services
{
    public class CommentService : ICommentService
    {
        private readonly IMusicPortalRepository repos;

        public CommentService(IMusicPortalRepository repo)
        {
            repos = repo;
        }

        public async Task CreateComment(CommentModel comment)
        {
            await repos.CreateComment(comment);
            await repos.Save();
        }

        public async Task<CommentModel?> GetCommentById(int id)
        {
            return await repos.GetCommentById(id);
        }

        public async Task<List<CommentModel>> GetAllComments()
        {
            return await repos.GetAllComments();
        }

        public async Task DeleteComment(int id)
        {
            await repos.DeleteComment(id);
            await repos.Save();
        }
    }
}