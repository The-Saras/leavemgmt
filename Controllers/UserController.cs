using Microsoft.AspNetCore.Mvc;
using Server.Models;

using Server.Interfaces;


namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController: ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] User newUser)
        {
            var createdUser = await _userService.CreateUserAsync(newUser);
            return Ok(createdUser);
        }

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            var allUsers = await _userService.GetUsersAsync();
            return Ok(allUsers);
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] User newUser)
        {
            try
            {
                var createdUser = await _userService.RegisteruserAsync(newUser);
                return Ok(new { message = "Registration successful", user = createdUser });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginRequest)
        {
            var token = await _userService.LoginUserAsync(loginRequest.Username, loginRequest.PasswordHash);
            if(token == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }
            return Ok(new{token});
        }
    }
}