
using System.Security.Claims;
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Farmer,NGO")]
    public class CommunityController : ControllerBase
    {
        private readonly IUserService _userService;

        public CommunityController(IUserService userService)
        {
            _userService = userService;
        }

        // CREATE COMMUNITY REQUEST - FARMER ONLY
        [HttpPost("request")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> CreateRequest(
            [FromBody] CreateCommunityRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int farmerUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid farmer information."
                });
            }

            try
            {
                int requestId =
                    await _userService.CreateCommunityRequestAsync(
                        farmerUserId,
                        request
                    );

                return Ok(new
                {
                    success = true,
                    message = "Community request created successfully.",
                    data = new
                    {
                        RequestId = requestId
                    }
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // GET COMMUNITY REQUESTS - FARMER AND NGO
        [HttpGet("requests")]
        public async Task<IActionResult> GetRequests()
        {
            var requests =
                await _userService.GetCommunityRequestsAsync();

            return Ok(new
            {
                success = true,
                message = "Community requests retrieved successfully.",
                data = requests
            });
        }


        [HttpPut("assign")]
        [Authorize(Roles = "NGO")]
        public async Task<IActionResult> AssignRequest(
            [FromBody] AssignCommunityRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int ngoUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid NGO information."
                });
            }

            try
            {
                bool assigned =
                    await _userService.AssignCommunityRequestAsync(
                        ngoUserId,
                        request.RequestId
                    );

                if (!assigned)
                {
                    return Conflict(new
                    {
                        success = false,
                        message = "This request is already assigned or unavailable."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Community request accepted successfully."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("my-requests")]
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> GetMyRequests()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int farmerUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid farmer information."
                });
            }

            var requests =
                await _userService.GetFarmerRequestsAsync(farmerUserId);

            return Ok(new
            {
                success = true,
                message = "Your community requests retrieved successfully.",
                data = requests
            });
        }

        [HttpGet("ngo/my-requests")]
        [Authorize(Roles = "NGO")]
        public async Task<IActionResult> GetNGOAssignedRequests()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int ngoUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid NGO information."
                });
            }

            var requests =
                await _userService.GetNGOAssignedRequestsAsync(ngoUserId);

            return Ok(new
            {
                success = true,
                message = "Your assigned community requests retrieved successfully.",
                data = requests
            });
        }

    }
}
