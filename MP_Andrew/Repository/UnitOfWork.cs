using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MusicPortalContext cont;

        public UnitOfWork(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task Save()
        {
            await cont.SaveChangesAsync();
        }
    }
}