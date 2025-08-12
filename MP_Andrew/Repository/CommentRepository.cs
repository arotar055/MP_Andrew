using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly MusicPortalContext cont;

        public CommentRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<CommentModel>> GetAllComments()
        {
            return await cont.Comments
                .Include(c => c.Song)
                .Include(c => c.User)
                .ToListAsync();
        }

        public async Task<CommentModel?> GetCommentById(int id)
        {
            return await cont.Comments
                .Include(c => c.Song)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == id);
        }

        public async Task CreateComment(CommentModel comment)
        {
            await cont.Comments.AddAsync(comment);
        }

        public void UpdateComment(CommentModel comment)
        {
            cont.Comments.Update(comment);
        }

        public async Task DeleteComment(int id)
        {
            var entity = await cont.Comments.FindAsync(id);
            if (entity != null) cont.Comments.Remove(entity);
        }
    }
}