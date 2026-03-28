
//using LogInSignUpAPI.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;

//namespace LogInSignUpAPI.Controllers
//{
//    [ApiController]
//    [Route("api/user")]
//    [Authorize] 
//    public class UserController : ControllerBase
//    {
//        private readonly IUserRepository _userRepository;

//        public UserController(IUserRepository userRepository)
//        {
//            _userRepository = userRepository;
//        }

//        [HttpGet("me")]
//        public async Task<IActionResult> GetCurrentUser()
//        {
//            var email = User.FindFirstValue(ClaimTypes.Email);

//            if (string.IsNullOrEmpty(email))
//                return Unauthorized();

//            var user = await _userRepository.GetByEmailAsync(email);

//            if (user == null)
//                return NotFound();

//            return Ok(new
//            {
//                user.Id,
//                user.FullName,
//                user.Username,
//                user.Email,
//                user.CreatedAt
//            });
//        }
//    }
//}
