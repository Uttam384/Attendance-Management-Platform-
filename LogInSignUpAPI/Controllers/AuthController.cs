
using LogInSignUpAPI.DTO;
using LogInSignUpAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LogInSignUpAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("check-username")]
        public async Task<IActionResult> CheckUsername([FromQuery] string username)
        {
            var isAvailable = await _authService.IsUsernameAvailableAsync(username);
            return Ok(new { username, isAvailable });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var token = await _authService.RegisterAsync(request);
            if (token == true)
                return Ok(new { success = true, message = "SignUp Successfull" });
            return BadRequest(new { success = false, message = "SignUp Not Successfull" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var (token, user) = await _authService.LoginAsync(request);
            user.PasswordHash = string.Empty;
            return Ok(new { success = true, token, user });
        }
        [Authorize]
        [HttpGet("whoami")]
        public IActionResult WhoAmI()
        {
            return Ok(new
            {
                IsAuthenticated = User.Identity?.IsAuthenticated,
                Claims = User.Claims.Select(c => new { c.Type, c.Value })
            });
        }

    }
    [ApiController]
    [Route("api/menu")]
    [Authorize]
    public class MenuController : ControllerBase
    {
        [HttpGet("sidebar")]
        public IActionResult GetSidebarMenus()
        {
            var menus = new[]
            {
                new { id = 1, label = "Service Desk" },
                new { id = 2, label = "Employee Self Service" },
                new { id = 3, label = "Performance Management" },
                new { id = 4, label = "Attendance & Leave Management" }
            };

            return Ok(menus);
        }
    }


}

    

    
