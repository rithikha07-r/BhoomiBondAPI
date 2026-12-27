namespace BhoomiBondAPI.Models
{
    public class VolunteerAssignmentResponse
    {
        public int AssignmentId { get; set; }
        public int NGOUserId { get; set; }
        public string NGOName { get; set; } = string.Empty;
        public int VolunteerUserId { get; set; }
        public int? RequestId { get; set; }
        public string? RequestTitle { get; set; }
        public DateTime AssignedDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}