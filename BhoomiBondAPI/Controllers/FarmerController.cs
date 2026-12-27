
using System.Security.Claims;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Farmer")]
    public class FarmerController : ControllerBase
    {
        private readonly IUserService _userService;

        public FarmerController(IUserService userService)
        {
            _userService = userService;
        }

        // GET FARMER PROFILE
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid user information."
                });
            }

            var profile = await _userService.GetFarmerProfileAsync(userId);

            if (profile == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Farmer profile not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Farmer profile retrieved successfully.",
                data = profile
            });
        }
    }
}
