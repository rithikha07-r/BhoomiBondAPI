
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAuthController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetUserDetails()
        {
            return Ok(new
            {
                success = true,
                message = "JWT authentication successful!",

                userId = User.FindFirst(
                    ClaimTypes.NameIdentifier)?.Value,

                name = User.FindFirst(
                    ClaimTypes.Name)?.Value,

                email = User.FindFirst(
                    ClaimTypes.Email)?.Value,

                role = User.FindFirst(
                    ClaimTypes.Role)?.Value
            });
        }

        [HttpGet("farmer")]
        [Authorize(Roles = "Farmer")]
        public IActionResult FarmerOnly()
        {
            return Ok(new
            {
                success = true,
                message = "Welcome! Farmer access granted."
            });
        }
    }
}
