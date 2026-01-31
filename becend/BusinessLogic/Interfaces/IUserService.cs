using DataAccess.Data.Entities;

namespace BusinessLogic.Interfaces;

public interface IUserService
{
    Task<User?> GetUserByIdAsync(int userId);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User> CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task DeleteUserAsync(int userId);
    
    // Аутентифікація
    Task<User> RegisterAsync(string username, string email, string password);
    Task<User?> LoginAsync(string email, string password);
    string GenerateJwtToken(User user);
}
