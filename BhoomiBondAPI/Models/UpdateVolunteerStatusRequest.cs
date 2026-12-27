namespace BhoomiBondAPI.Models
{
    public class UpdateVolunteerStatusRequest
    {
        public int AssignmentId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}