using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface ISongRepository
    {
        Task<List<SongModel>> GetAllSongs();
        Task<SongModel?> GetSongById(int id);
        Task CreateSong(SongModel song);
        Task UpdateSong(SongModel song);
        Task DeleteSong(int id);
    }
}