using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface IRoleRepository
    {
        Task<List<RoleModel>> GetAllRoles();
        Task<RoleModel?> GetRoleById(int id);
        Task CreateRole(RoleModel role);
        void UpdateRole(RoleModel role);
        Task DeleteRole(int id);
    }
}