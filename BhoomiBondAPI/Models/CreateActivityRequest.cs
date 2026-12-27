
namespace BhoomiBondAPI.Models
{
    public class CreateActivityRequest
    {
        public int? ProgrammeId { get; set; }

        public string ActivityName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? ActivityDate { get; set; }
    }
}
