
namespace BhoomiBondAPI.Models
{
    public class CommunityRequestResponse
    {
        public int RequestId { get; set; }

        public int FarmerUserId { get; set; }

        public string FarmerName { get; set; } = string.Empty;

        public int? NGOUserId { get; set; }

        public string? NGOName { get; set; }

        public string RequestTitle { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
