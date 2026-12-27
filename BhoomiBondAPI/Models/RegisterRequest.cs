
namespace BhoomiBondAPI.Models
{
    public class RegisterRequest
    {
        // Common registration details
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string RoleName { get; set; } = string.Empty;


        // Farmer details
        public string? CropName { get; set; }

        public decimal? LandSize { get; set; }


        // Student details
        public string? College { get; set; }

        public string? Course { get; set; }

        public string? StudyYear { get; set; }


        // NGO details
        public string? OrganisationName { get; set; }

        public string? SupportType { get; set; }
    }
}
