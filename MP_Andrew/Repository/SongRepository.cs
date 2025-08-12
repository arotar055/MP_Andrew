using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusicPortalContext cont;

        public SongRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<SongModel>> GetAllSongs()
        {
            return await cont.Songs
                .Include(s => s.Release)
                    .ThenInclude(r => r.Performer)
                .Include(s => s.UploadedByUser)
                .ToListAsync();
        }

        public async Task<SongModel?> GetSongById(int id)
        {
            return await cont.Songs
                .Include(s => s.Release)
                    .ThenInclude(r => r.Performer)
                .Include(s => s.UploadedByUser)
                .FirstOrDefaultAsync(s => s.SongId == id);
        }

        public async Task CreateSong(SongModel song)
        {
            await cont.Songs.AddAsync(song);
        }

        public async Task UpdateSong(SongModel song)
        {
            cont.Songs.Update(song);
            await Task.CompletedTask;
        }

        public async Task DeleteSong(int id)
        {
            var entity = await cont.Songs.FindAsync(id);
            if (entity != null) cont.Songs.Remove(entity);
        }
    }
}