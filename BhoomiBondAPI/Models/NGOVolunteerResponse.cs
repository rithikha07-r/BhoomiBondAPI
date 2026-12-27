namespace BhoomiBondAPI.Models
{
    public class NGOVolunteerResponse
    {
        public int AssignmentId { get; set; }
        public int VolunteerUserId { get; set; }
        public string VolunteerName { get; set; } = string.Empty;
        public string VolunteerEmail { get; set; } = string.Empty;
        public string VolunteerPhone { get; set; } = string.Empty;
        public int? RequestId { get; set; }
        public string? RequestTitle { get; set; }
        public DateTime AssignedDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}