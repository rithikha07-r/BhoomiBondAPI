
namespace BhoomiBondAPI.Models
{
    public class ActivityResponse
    {
        public int ActivityId { get; set; }

        public int StudentUserId { get; set; }

        public int? ProgrammeId { get; set; }

        public string ActivityName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? ActivityDate { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
