using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface IGenreRepository
    {
        Task<List<GenreModel>> GetAllGenres();
        Task<GenreModel?> GetGenreById(int id);
        Task CreateGenre(GenreModel genre);
        void UpdateGenre(GenreModel genre);
        Task DeleteGenre(int id);
    }
}