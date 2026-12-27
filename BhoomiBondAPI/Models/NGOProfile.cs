
namespace BhoomiBondAPI.Models
{
    public class NGOProfile
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string OrganisationName { get; set; } = string.Empty;

        public string SupportType { get; set; } = string.Empty;
    }
}
