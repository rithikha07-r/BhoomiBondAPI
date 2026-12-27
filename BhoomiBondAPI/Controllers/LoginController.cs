
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 400,
                    StatusMessage = "Bad Request",
                    Message = "Email and password are required."
                });
            }

            // Verify login credentials
            var user = await _userService.LoginAsync(request);

            if (user == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 401,
                    StatusMessage = "Unauthorized",
                    Message = "Invalid email or password."
                });
            }

            // Generate JWT token
            string token = _userService.GenerateJwtToken(user);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                StatusCode = 200,
                StatusMessage = "OK",
                Message = "Login successful.",

                Data = new
                {
                    user.UserId,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.Location,
                    user.RoleId,
                    user.RoleName,
                    Token = token
                }
            });
        }
    }
}
