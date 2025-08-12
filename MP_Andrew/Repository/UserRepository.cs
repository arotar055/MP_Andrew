using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly MusicPortalContext cont;

        public UserRepository(MusicPortalContext context)
        {
            cont = context;
        }

        public async Task<List<UserModel>> GetAllUsers()
        {
            return await cont.Users.Include(u => u.Role).ToListAsync();
        }

        public async Task<UserModel?> GetUserById(int id)
        {
            return await cont.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task CreateUser(UserModel user)
        {
            await cont.Users.AddAsync(user);
        }

        public async Task DeleteUser(int id)
        {
            var entity = await cont.Users.FindAsync(id);
            if (entity != null) cont.Users.Remove(entity);
        }
    }
}