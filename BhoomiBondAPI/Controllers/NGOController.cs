
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "NGO")]
    public class NGOController : ControllerBase
    {
        private readonly IUserService _userService;

        public NGOController(IUserService userService)
        {
            _userService = userService;
        }

        // GET NGO PROFILE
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

            var profile = await _userService.GetNGOProfileAsync(userId);

            if (profile == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "NGO profile not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "NGO profile retrieved successfully.",
                data = profile
            });
        }

        // ASSIGN VOLUNTEER
        [HttpPost("assign-volunteer")]
        public async Task<IActionResult> AssignVolunteer(
            [FromBody] AssignVolunteerRequest request)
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
                int assignmentId =
                    await _userService.AssignVolunteerAsync(
                        ngoUserId,
                        request
                    );

                if (assignmentId == 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Volunteer or community request is invalid."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Volunteer assigned successfully.",
                    data = new
                    {
                        AssignmentId = assignmentId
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

        // GET NGO VOLUNTEERS
        [HttpGet("volunteers")]
        public async Task<IActionResult> GetVolunteers()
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

            var volunteers =
                await _userService.GetNGOVolunteersAsync(ngoUserId);

            return Ok(new
            {
                success = true,
                message = "NGO volunteers retrieved successfully.",
                data = volunteers
            });
        }

        // UPDATE VOLUNTEER STATUS
        [HttpPut("update-volunteer-status")]
        public async Task<IActionResult> UpdateVolunteerStatus(
            [FromBody] UpdateVolunteerStatusRequest request)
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
                bool updated =
                    await _userService.UpdateVolunteerStatusAsync(
                        ngoUserId,
                        request
                    );

                if (!updated)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Volunteer assignment not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Volunteer status updated successfully."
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

        // CREATE NGO PROGRAMME
        [HttpPost("create-programme")]
        public async Task<IActionResult> CreateProgramme(
            [FromBody] CreateProgrammeRequest request)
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
                int programmeId =
                    await _userService.CreateProgrammeAsync(
                        ngoUserId,
                        request
                    );

                return Ok(new
                {
                    success = true,
                    message = "NGO programme created successfully.",
                    data = new
                    {
                        ProgrammeId = programmeId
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

        // GET NGO PROGRAMMES
        [HttpGet("my-programmes")]
        public async Task<IActionResult> GetMyProgrammes()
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

            var programmes =
                await _userService.GetNGOProgrammesAsync(ngoUserId);

            return Ok(new
            {
                success = true,
                message = "NGO programmes retrieved successfully.",
                data = programmes
            });
        }

        // GET APPLICATIONS FOR NGO PROGRAMMES
        [HttpGet("applications")]
        public async Task<IActionResult> GetApplications()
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

            var applications =
                await _userService.GetNGOApplicationsAsync(ngoUserId);

            return Ok(new
            {
                success = true,
                message = "NGO programme applications retrieved successfully.",
                data = applications
            });
        }

        // UPDATE PROGRAMME APPLICATION STATUS
        [HttpPut("update-application-status")]
        public async Task<IActionResult> UpdateApplicationStatus(
            [FromBody] UpdateProgrammeApplicationStatusRequest request)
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
                bool updated =
                    await _userService.UpdateProgrammeApplicationStatusAsync(
                        ngoUserId,
                        request.ApplicationId,
                        request.Status
                    );

                if (!updated)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Programme application not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Programme application status updated successfully."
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


        // CREATE NGO IMPACT RECORD
        [HttpPost("create-impact")]
        public async Task<IActionResult> CreateImpactRecord(
            [FromBody] CreateImpactRequest request)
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
                int impactId =
                    await _userService.CreateImpactRecordAsync(
                        ngoUserId,
                        request
                    );

                return Ok(new
                {
                    success = true,
                    message = "Impact record created successfully.",
                    data = new
                    {
                        ImpactId = impactId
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

        // GET NGO IMPACT RECORDS
        [HttpGet("my-impact-records")]
        public async Task<IActionResult> GetMyImpactRecords()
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

            var records =
                await _userService.GetNGOImpactRecordsAsync(ngoUserId);

            return Ok(new
            {
                success = true,
                message = "Your impact records retrieved successfully.",
                data = records
            });
        }

    }
}
