using KtD_Lab_2.Data;
using KtD_Lab_2.Models;
using Microsoft.EntityFrameworkCore;

namespace KtD_Lab_2.Services;

public class UserService : IUserService
{
    private readonly MessengerDbContext _db;

    public UserService(MessengerDbContext db) => _db = db;

    public async Task<User> CreateUserAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я не може бути порожнім.");

        var user = new User { Name = name.Trim() };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetUserAsync(int userId) =>
        await _db.Users.FindAsync(userId);
}