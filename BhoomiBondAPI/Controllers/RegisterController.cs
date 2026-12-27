
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IUserService _userService;

        public RegisterController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            try
            {
                int userId = await _userService.RegisterAsync(request);

                return StatusCode(201, new ApiResponse<object>
                {
                    Success = true,
                    StatusCode = 201,
                    StatusMessage = "Created",
                    Message = "Registration completed successfully.",
                    Data = new
                    {
                        UserId = userId,
                        FullName = request.FullName,
                        Email = request.Email,
                        RoleName = request.RoleName
                    }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 400,
                    StatusMessage = "Bad Request",
                    Message = "Registration failed.",
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 500,
                    StatusMessage = "Internal Server Error",
                    Message = "Registration could not be completed.",
                    Errors = new List<string> { ex.Message }
                });
            }
        }
    }
}
