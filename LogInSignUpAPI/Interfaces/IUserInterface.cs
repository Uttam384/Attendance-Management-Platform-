using LogInSignUpAPI.Models;

namespace LogInSignUpAPI.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> UsernameExistsAsync(string username);
        Task CreateAsync(User user);
    }
}
