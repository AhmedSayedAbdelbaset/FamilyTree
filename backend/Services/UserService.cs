using Microsoft.EntityFrameworkCore;
using Models;
using Infrastructure;
using System.Security.Cryptography;
using System.Text;

namespace Services;
public class UserService : IUserService
{
    private readonly AppDbContext _db;
    public UserService(AppDbContext db) { _db = db; }

    public async Task<User?> ValidateUserAsync(string usernameOrEmail, string password)
    {
        var user = await _db.Users.Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserName == usernameOrEmail || u.Email == usernameOrEmail);
        if (user == null) return null;
        // simple hash compare (for demo) - replace with proper password hashing (BCrypt)
        var hash = ComputeHash(password);
        if (user.PasswordHash != hash) return null;
        return user;
    }

    public async Task<User> CreateUserAsync(string username, string email, string password, int roleId)
    {
        var user = new User {
            UserName = username,
            Email = email,
            PasswordHash = ComputeHash(password),
            RoleId = roleId,
            CreatedAt = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    private string ComputeHash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}
