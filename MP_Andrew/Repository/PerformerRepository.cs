using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class PerformerRepository : IPerformerRepository
    {
        private readonly MusicPortalContext cont;

        public PerformerRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<PerformerModel>> GetAllPerformers()
        {
            return await cont.Performers.ToListAsync();
        }

        public async Task<PerformerModel?> GetPerformerById(int id)
        {
            return await cont.Performers.FindAsync(id);
        }

        public async Task CreatePerformer(PerformerModel performer)
        {
            await cont.Performers.AddAsync(performer);
        }

        public void UpdatePerformer(PerformerModel performer)
        {
            cont.Performers.Update(performer);
        }

        public async Task DeletePerformer(int id)
        {
            var entity = await cont.Performers.FindAsync(id);
            if (entity != null) cont.Performers.Remove(entity);
        }
    }
}