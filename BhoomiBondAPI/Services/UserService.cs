
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using BhoomiBondAPI.Models;
using BhoomiBondAPI.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace BhoomiBondAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public UserService(
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        // USER REGISTRATION
        public async Task<int> RegisterAsync(RegisterRequest request)
        {
            // Validate common fields
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                string.IsNullOrWhiteSpace(request.Location) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException(
                    "All common registration fields are required.");
            }

            if (!new EmailAddressAttribute().IsValid(request.Email))
            {
                throw new ArgumentException("Enter a valid email address.");
            }

            if (!Regex.IsMatch(request.PhoneNumber, @"^[5-9][0-9]{9}$"))
            {
                throw new ArgumentException(
                    "Enter a valid 10-digit phone number.");
            }

            if (request.Password.Length < 8)
            {
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
            }

            // Normalize role name
            string roleName = request.RoleName.Trim();

            if (roleName.Equals("Farmer",
                StringComparison.OrdinalIgnoreCase))
            {
                roleName = "Farmer";
            }
            else if (roleName.Equals("Student",
                StringComparison.OrdinalIgnoreCase))
            {
                roleName = "Student";
            }
            else if (roleName.Equals("NGO",
                StringComparison.OrdinalIgnoreCase))
            {
                roleName = "NGO";
            }
            else
            {
                throw new ArgumentException("Invalid user role.");
            }

            request.RoleName = roleName;

            // Validate farmer details
            if (roleName == "Farmer" &&
                (string.IsNullOrWhiteSpace(request.CropName) ||
                 request.LandSize == null ||
                 request.LandSize <= 0))
            {
                throw new ArgumentException(
                    "Crop name and valid land size are required.");
            }

            // Validate student details
            if (roleName == "Student" &&
                (string.IsNullOrWhiteSpace(request.College) ||
                 string.IsNullOrWhiteSpace(request.Course) ||
                 string.IsNullOrWhiteSpace(request.StudyYear)))
            {
                throw new ArgumentException(
                    "College, course and study year are required.");
            }

            // Validate NGO details
            if (roleName == "NGO" &&
                (string.IsNullOrWhiteSpace(request.OrganisationName) ||
                 string.IsNullOrWhiteSpace(request.SupportType)))
            {
                throw new ArgumentException(
                    "Organisation name and support type are required.");
            }

            // Hash password
            var user = new User();

            string passwordHash = _passwordHasher.HashPassword(
                user,
                request.Password
            );

            // Save user
            return await _userRepository.RegisterUserAsync(
                request,
                passwordHash
            );
        }

        // USER LOGIN
        public async Task<User?> LoginAsync(LoginRequest request)
        {
            // Find user by email
            var user = await _userRepository.GetUserByEmailAsync(
                request.Email.Trim()
            );

            if (user == null)
            {
                return null;
            }

            // Verify password
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }

        // GENERATE JWT TOKEN
        public string GenerateJwtToken(User user)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT key is missing.");

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(ClaimTypes.Name, user.FullName),

                new Claim(ClaimTypes.Email, user.Email),

                new Claim(ClaimTypes.Role, user.RoleName)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(
                        _configuration["Jwt:ExpiryMinutes"] ?? "60")
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // GET FARMER PROFILE
        public async Task<FarmerProfile?> GetFarmerProfileAsync(int userId)
        {
            return await _userRepository.GetFarmerProfileAsync(userId);
        }

        // GET STUDENT PROFILE
        public async Task<StudentProfile?> GetStudentProfileAsync(int userId)
        {
            return await _userRepository.GetStudentProfileAsync(userId);
        }

        // GET NGO PROFILE
        public async Task<NGOProfile?> GetNGOProfileAsync(int userId)
        {
            return await _userRepository.GetNGOProfileAsync(userId);
        }

        // CREATE FARMER COMMUNITY REQUEST
        public async Task<int> CreateCommunityRequestAsync(
            int farmerUserId,
            CreateCommunityRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RequestTitle))
            {
                throw new ArgumentException(
                    "Request title is required.");
            }

            if (request.RequestTitle.Length > 150)
            {
                throw new ArgumentException(
                    "Request title cannot exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                throw new ArgumentException(
                    "Request description is required.");
            }

            if (request.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
            }

            return await _userRepository.CreateCommunityRequestAsync(
                farmerUserId,
                request
            );
        }

        // GET COMMUNITY REQUESTS
        public async Task<List<CommunityRequestResponse>> GetCommunityRequestsAsync()
        {
            return await _userRepository.GetCommunityRequestsAsync();
        }

        public async Task<bool> AssignCommunityRequestAsync(
            int ngoUserId,
            int requestId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (requestId <= 0)
            {
                throw new ArgumentException("Invalid request ID.");
            }

            return await _userRepository.AssignCommunityRequestAsync(
                ngoUserId,
                requestId
            );
        }

        public async Task<List<CommunityRequestResponse>> GetFarmerRequestsAsync(
            int farmerUserId)
        {
            if (farmerUserId <= 0)
            {
                throw new ArgumentException("Invalid farmer information.");
            }

            return await _userRepository.GetFarmerRequestsAsync(farmerUserId);
        }

        public async Task<List<CommunityRequestResponse>> GetNGOAssignedRequestsAsync(
            int ngoUserId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            return await _userRepository.GetNGOAssignedRequestsAsync(ngoUserId);
        }

        public async Task<int> AssignVolunteerAsync(
            int ngoUserId,
            AssignVolunteerRequest request)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (request.VolunteerUserId <= 0)
            {
                throw new ArgumentException("Invalid volunteer ID.");
            }

            if (request.RequestId.HasValue && request.RequestId.Value <= 0)
            {
                throw new ArgumentException("Invalid request ID.");
            }

            return await _userRepository.AssignVolunteerAsync(
                ngoUserId,
                request
            );
        }

        public async Task<List<VolunteerAssignmentResponse>> GetStudentAssignmentsAsync(
            int studentUserId)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            return await _userRepository.GetStudentAssignmentsAsync(studentUserId);
        }

        public async Task<List<NGOVolunteerResponse>> GetNGOVolunteersAsync(
            int ngoUserId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            return await _userRepository.GetNGOVolunteersAsync(ngoUserId);
        }

        public async Task<bool> UpdateVolunteerStatusAsync(
            int ngoUserId,
            UpdateVolunteerStatusRequest request)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (request.AssignmentId <= 0)
            {
                throw new ArgumentException("Invalid assignment ID.");
            }

            var allowedStatuses = new[]
            {
        "Assigned",
        "Completed",
        "Cancelled"
    };

            if (!allowedStatuses.Contains(request.Status))
            {
                throw new ArgumentException(
                    "Status must be Assigned, Completed, or Cancelled."
                );
            }

            return await _userRepository.UpdateVolunteerStatusAsync(
                ngoUserId,
                request
            );
        }
        // CREATE NGO PROGRAMME
        public async Task<int> CreateProgrammeAsync(
            int ngoUserId,
            CreateProgrammeRequest request)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (string.IsNullOrWhiteSpace(request.ProgrammeName) ||
                request.ProgrammeName.Length > 150)
            {
                throw new ArgumentException(
                    "Programme name is required and must not exceed 150 characters.");
            }

            if (string.IsNullOrWhiteSpace(request.Description) ||
                request.Description.Length > 1000)
            {
                throw new ArgumentException(
                    "Description is required and must not exceed 1000 characters.");
            }

            if (string.IsNullOrWhiteSpace(request.Location) ||
                request.Location.Length > 150)
            {
                throw new ArgumentException(
                    "Location is required and must not exceed 150 characters.");
            }

            if (request.StartDate.Date < DateTime.Today)
            {
                throw new ArgumentException(
                    "Programme start date cannot be in the past.");
            }

            if (request.EndDate.Date < request.StartDate.Date)
            {
                throw new ArgumentException(
                    "End date cannot be before start date.");
            }

            return await _userRepository.CreateProgrammeAsync(
                ngoUserId,
                request
            );
        }

        // GET NGO PROGRAMMES
        public async Task<List<ProgrammeResponse>> GetNGOProgrammesAsync(
            int ngoUserId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            return await _userRepository.GetNGOProgrammesAsync(ngoUserId);
        }

        // GET AVAILABLE PROGRAMMES FOR STUDENTS
        public async Task<List<StudentProgrammeResponse>> GetAvailableProgrammesAsync()
        {
            return await _userRepository.GetAvailableProgrammesAsync();
        }

        // APPLY FOR NGO PROGRAMME
        public async Task<int> ApplyForProgrammeAsync(
            int studentUserId,
            ApplyProgrammeRequest request)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            if (request.ProgrammeId <= 0)
            {
                throw new ArgumentException("Invalid programme ID.");
            }

            return await _userRepository.ApplyForProgrammeAsync(
                studentUserId,
                request
            );
        }

        // GET STUDENT APPLICATIONS
        public async Task<List<ProgrammeApplicationResponse>>
            GetStudentApplicationsAsync(int studentUserId)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            return await _userRepository.GetStudentApplicationsAsync(
                studentUserId
            );
        }

        // GET APPLICATIONS FOR NGO PROGRAMMES
        public async Task<List<NGOApplicationResponse>> GetNGOApplicationsAsync(
            int ngoUserId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            return await _userRepository.GetNGOApplicationsAsync(ngoUserId);
        }

        // UPDATE PROGRAMME APPLICATION STATUS
        public async Task<bool> UpdateProgrammeApplicationStatusAsync(
            int ngoUserId,
            int applicationId,
            string status)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (applicationId <= 0)
            {
                throw new ArgumentException("Invalid application ID.");
            }

            string[] allowedStatuses = { "Accepted", "Rejected" };

            if (!allowedStatuses.Contains(status))
            {
                throw new ArgumentException(
                    "Status must be Accepted or Rejected.");
            }

            return await _userRepository.UpdateProgrammeApplicationStatusAsync(
                ngoUserId,
                applicationId,
                status
            );
        }


        // CREATE STUDENT ACTIVITY
        public async Task<int> CreateActivityAsync(
            int studentUserId,
            CreateActivityRequest request)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            if (string.IsNullOrWhiteSpace(request.ActivityName) ||
                request.ActivityName.Length > 150)
            {
                throw new ArgumentException(
                    "Activity name is required and must not exceed 150 characters.");
            }

            if (request.Description != null &&
                request.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
            }

            if (request.ActivityDate.HasValue &&
                request.ActivityDate.Value.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Activity date cannot be in the future.");
            }

            return await _userRepository.CreateActivityAsync(
                studentUserId,
                request
            );
        }

        // GET STUDENT ACTIVITIES
        public async Task<List<ActivityResponse>> GetStudentActivitiesAsync(
            int studentUserId)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            return await _userRepository.GetStudentActivitiesAsync(
                studentUserId
            );
        }

        // CREATE STUDENT CERTIFICATE
        public async Task<int> CreateCertificateAsync(
            int studentUserId,
            CreateCertificateRequest request)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            if (string.IsNullOrWhiteSpace(request.CertificateName) ||
                request.CertificateName.Length > 150)
            {
                throw new ArgumentException(
                    "Certificate name is required and must not exceed 150 characters.");
            }

            if (request.CertificateNumber != null &&
                request.CertificateNumber.Length > 50)
            {
                throw new ArgumentException(
                    "Certificate number cannot exceed 50 characters.");
            }

            return await _userRepository.CreateCertificateAsync(
                studentUserId,
                request
            );
        }

        // GET STUDENT CERTIFICATES
        public async Task<List<CertificateResponse>> GetStudentCertificatesAsync(
            int studentUserId)
        {
            if (studentUserId <= 0)
            {
                throw new ArgumentException("Invalid student information.");
            }

            return await _userRepository.GetStudentCertificatesAsync(
                studentUserId
            );
        }

        // CREATE NGO IMPACT RECORD
        public async Task<int> CreateImpactRecordAsync(
            int ngoUserId,
            CreateImpactRequest request)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            if (string.IsNullOrWhiteSpace(request.ImpactTitle) ||
                request.ImpactTitle.Length > 150)
            {
                throw new ArgumentException(
                    "Impact title is required and must not exceed 150 characters.");
            }

            if (request.Description != null &&
                request.Description.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
            }

            if (request.ImpactCategory != null &&
                request.ImpactCategory.Length > 100)
            {
                throw new ArgumentException(
                    "Impact category cannot exceed 100 characters.");
            }

            if (request.BeneficiariesCount < 0)
            {
                throw new ArgumentException(
                    "Beneficiaries count cannot be negative.");
            }

            return await _userRepository.CreateImpactRecordAsync(
                ngoUserId,
                request
            );
        }

        // GET NGO IMPACT RECORDS
        public async Task<List<ImpactResponse>> GetNGOImpactRecordsAsync(
            int ngoUserId)
        {
            if (ngoUserId <= 0)
            {
                throw new ArgumentException("Invalid NGO information.");
            }

            return await _userRepository.GetNGOImpactRecordsAsync(
                ngoUserId
            );
        }

    }
}
