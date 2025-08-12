using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class ReleaseRepository : IReleaseRepository
    {
        private readonly MusicPortalContext cont;

        public ReleaseRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<ReleaseModel>> GetAllReleases()
        {
            return await cont.Releases
                .Include(r => r.Performer)
                .Include(r => r.Genre)
                .ToListAsync();
        }

        public async Task<ReleaseModel?> GetReleaseById(int id)
        {
            return await cont.Releases
                .Include(r => r.Performer)
                .Include(r => r.Genre)
                .Include(r => r.Songs)
                    .ThenInclude(s => s.Comments)
                .FirstOrDefaultAsync(r => r.ReleaseId == id);
        }

        public async Task CreateRelease(ReleaseModel release)
        {
            await cont.Releases.AddAsync(release);
        }

        public void UpdateRelease(ReleaseModel release)
        {
            cont.Releases.Update(release);
        }

        public async Task DeleteRelease(int id)
        {
            var entity = await cont.Releases.FindAsync(id);
            if (entity != null) cont.Releases.Remove(entity);
        }
    }
}