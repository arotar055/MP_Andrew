using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MusicPortalContext cont;

        public GenreRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<GenreModel>> GetAllGenres()
        {
            return await cont.Genres.ToListAsync();
        }

        public async Task<GenreModel?> GetGenreById(int id)
        {
            return await cont.Genres.FindAsync(id);
        }

        public async Task CreateGenre(GenreModel genre)
        {
            await cont.Genres.AddAsync(genre);
        }

        public void UpdateGenre(GenreModel genre)
        {
            cont.Genres.Update(genre);
        }

        public async Task DeleteGenre(int id)
        {
            var entity = await cont.Genres.FindAsync(id);
            if (entity != null) cont.Genres.Remove(entity);
        }
    }
}