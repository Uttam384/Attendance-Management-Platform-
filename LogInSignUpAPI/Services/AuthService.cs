using LogInSignUpAPI.DTO;
using LogInSignUpAPI.Helpers;
using LogInSignUpAPI.Interfaces;
using LogInSignUpAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LogInSignUpAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public async Task<bool> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.GetByEmailAsync(request.Email) != null)
                throw new Exception("Email already registered");

            if (await _userRepository.UsernameExistsAsync(request.Username))
                throw new Exception("Username already taken");

            var user = new User
            {
                FullName = request.FullName,
                Username = request.Username,
                Email = request.Email,
                PasswordHash =  BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            try
            {
                await _userRepository.CreateAsync(user);
            }
            catch (DbUpdateException)
            {
                throw new Exception("Username or email already exists");
            }

            return true;
        }

        public async Task<(string,User)> LoginAsync(LoginRequest request)
        {  

            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return (JwtTokenGenerator.GenerateToken(user, _config),user);
        }

        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            return !await _userRepository.UsernameExistsAsync(username);
        }
    }
}
