
namespace BhoomiBondAPI.Models
{
    public class FarmerProfile
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string CropName { get; set; } = string.Empty;

        public decimal LandSize { get; set; }
    }
}
