using MP_Andrew.Models;

namespace MP_Andrew.Services
{
    public interface IAccountService
    {
        Task<UserModel?> ValidateUser(LoginModel model);
        Task RegisterUser(RegisterModel model);
        Task RegisterUserWithRole(RegisterModel model, int roleId);
    }
}