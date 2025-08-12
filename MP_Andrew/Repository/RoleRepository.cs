using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly MusicPortalContext cont;

        public RoleRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<RoleModel>> GetAllRoles()
        {
            return await cont.Roles.ToListAsync();
        }

        public async Task<RoleModel?> GetRoleById(int id)
        {
            return await cont.Roles.FindAsync(id);
        }

        public async Task CreateRole(RoleModel role)
        {
            await cont.Roles.AddAsync(role);
        }

        public void UpdateRole(RoleModel role)
        {
            cont.Roles.Update(role);
        }

        public async Task DeleteRole(int id)
        {
            var entity = await cont.Roles.FindAsync(id);
            if (entity != null) cont.Roles.Remove(entity);
        }
    }
}