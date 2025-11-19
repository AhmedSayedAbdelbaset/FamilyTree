using Models;

namespace Services;
public interface IUserService
{
    Task<User?> ValidateUserAsync(string usernameOrEmail, string password);
    Task<User> CreateUserAsync(string username, string email, string password, int roleId);
}
