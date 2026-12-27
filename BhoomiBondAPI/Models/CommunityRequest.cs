
namespace BhoomiBondAPI.Models
{
    public class CommunityRequest
    {
        public int RequestId { get; set; }

        public int FarmerUserId { get; set; }

        public int? NGOUserId { get; set; }

        public string RequestTitle { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime RequestDate { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
