
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class StudentController : ControllerBase
    {
        private readonly IUserService _userService;

        public StudentController(IUserService userService)
        {
            _userService = userService;
        }

        // GET STUDENT PROFILE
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

            var profile = await _userService.GetStudentProfileAsync(userId);

            if (profile == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Student profile not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Student profile retrieved successfully.",
                data = profile
            });
        }


        [HttpGet("my-assignments")]
        public async Task<IActionResult> GetMyAssignments()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            var assignments =
                await _userService.GetStudentAssignmentsAsync(studentUserId);

            return Ok(new
            {
                success = true,
                message = "Your volunteer assignments retrieved successfully.",
                data = assignments
            });
        }
        // GET AVAILABLE PROGRAMMES
        [HttpGet("available-programmes")]
        public async Task<IActionResult> GetAvailableProgrammes()
        {
            var programmes =
                await _userService.GetAvailableProgrammesAsync();

            return Ok(new
            {
                success = true,
                message = "Available programmes retrieved successfully.",
                data = programmes
            });
        }

        // APPLY FOR NGO PROGRAMME
        [HttpPost("apply-programme")]
        public async Task<IActionResult> ApplyForProgramme(
            [FromBody] ApplyProgrammeRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            try
            {
                int applicationId =
                    await _userService.ApplyForProgrammeAsync(
                        studentUserId,
                        request
                    );

                if (applicationId == 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Programme is unavailable or you have already applied."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Programme application submitted successfully.",
                    data = new
                    {
                        ApplicationId = applicationId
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

        // GET STUDENT APPLICATIONS
        [HttpGet("my-applications")]
        public async Task<IActionResult> GetMyApplications()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            var applications =
                await _userService.GetStudentApplicationsAsync(studentUserId);

            return Ok(new
            {
                success = true,
                message = "Your programme applications retrieved successfully.",
                data = applications
            });
        }


        // CREATE STUDENT ACTIVITY
        [HttpPost("create-activity")]
        public async Task<IActionResult> CreateActivity(
            [FromBody] CreateActivityRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            try
            {
                int activityId =
                    await _userService.CreateActivityAsync(
                        studentUserId,
                        request
                    );

                return Ok(new
                {
                    success = true,
                    message = "Activity created successfully.",
                    data = new
                    {
                        ActivityId = activityId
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

        // GET STUDENT ACTIVITIES
        [HttpGet("my-activities")]
        public async Task<IActionResult> GetMyActivities()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            var activities =
                await _userService.GetStudentActivitiesAsync(studentUserId);

            return Ok(new
            {
                success = true,
                message = "Your activities retrieved successfully.",
                data = activities
            });
        }

        // CREATE STUDENT CERTIFICATE
        [HttpPost("create-certificate")]
        public async Task<IActionResult> CreateCertificate(
            [FromBody] CreateCertificateRequest request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            try
            {
                int certificateId =
                    await _userService.CreateCertificateAsync(
                        studentUserId,
                        request
                    );

                return Ok(new
                {
                    success = true,
                    message = "Certificate created successfully.",
                    data = new
                    {
                        CertificateId = certificateId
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

        // GET STUDENT CERTIFICATES
        [HttpGet("my-certificates")]
        public async Task<IActionResult> GetMyCertificates()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out int studentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Invalid student information."
                });
            }

            var certificates =
                await _userService.GetStudentCertificatesAsync(studentUserId);

            return Ok(new
            {
                success = true,
                message = "Your certificates retrieved successfully.",
                data = certificates
            });
        }

    }
}
