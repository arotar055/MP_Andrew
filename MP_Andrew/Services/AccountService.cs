using MP_Andrew.Models;
using MP_Andrew.Repositories;

namespace MP_Andrew.Services
{
    public class AccountService : IAccountService
    {
        private readonly IMusicPortalRepository repos;
        private readonly IHashService hashServ;

        public AccountService(IMusicPortalRepository repo, IHashService hashService)
        {
            repos = repo;
            hashServ = hashService;
        }

        public async Task<UserModel?> ValidateUser(LoginModel model)
        {
            var allUsers = await repos.GetAllUsers();
            var user = allUsers.FirstOrDefault(u => u.UserNickname == model.Login);
            if (user == null) return null;

            var computed = hashServ.ComputeHash(user.Pepper, model.Password);
            if (computed.Equals(user.Password, StringComparison.OrdinalIgnoreCase))
                return user;

            return null;
        }

        public async Task RegisterUser(RegisterModel model)
        {
            var allUsers = await repos.GetAllUsers();
            if (allUsers.Any(u => u.UserNickname == model.Login))
                throw new Exception("A user with this login already exists.");

            var pepper = hashServ.GenerateSalt();
            var hashed = hashServ.ComputeHash(pepper, model.Password);

            var newUser = new UserModel
            {
                UserNickname = model.Login,
                Pepper = pepper,
                Password = hashed,
                RoleId = 2
            };

            await repos.CreateUser(newUser);
            await repos.Save();
        }

        public async Task RegisterUserWithRole(RegisterModel model, int roleId)
        {
            var allUsers = await repos.GetAllUsers();
            if (allUsers.Any(u => u.UserNickname == model.Login))
                throw new Exception("A user with this login already exists.");

            var pepper = hashServ.GenerateSalt();
            var hashed = hashServ.ComputeHash(pepper, model.Password);

            var newUser = new UserModel
            {
                UserNickname = model.Login,
                Pepper = pepper,
                Password = hashed,
                RoleId = roleId
            };

            await repos.CreateUser(newUser);
            await repos.Save();
        }
    }
}