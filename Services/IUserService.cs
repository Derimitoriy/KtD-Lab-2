using KtD_Lab_2.Models;

namespace KtD_Lab_2.Services;

public interface IUserService
{
    Task<User> CreateUserAsync(string name);
    Task<User?> GetUserAsync(int userId);
}