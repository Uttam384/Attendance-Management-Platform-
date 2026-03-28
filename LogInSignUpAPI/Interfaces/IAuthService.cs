using LogInSignUpAPI.DTO;
using LogInSignUpAPI.Models;

namespace LogInSignUpAPI.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequest request);
        Task<(string, User)> LoginAsync(LoginRequest request);
        Task<bool> IsUsernameAvailableAsync(string username);
    }
}
