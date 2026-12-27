
namespace BhoomiBondAPI.Models
{
    public class StudentProfile
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string College { get; set; } = string.Empty;

        public string Course { get; set; } = string.Empty;

        public string StudyYear { get; set; } = string.Empty;
    }
}
