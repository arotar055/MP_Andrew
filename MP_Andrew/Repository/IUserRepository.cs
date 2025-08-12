using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface IUserRepository
    {
        Task<List<UserModel>> GetAllUsers();
        Task<UserModel?> GetUserById(int id);
        Task CreateUser(UserModel user);
        Task DeleteUser(int id);
    }
}