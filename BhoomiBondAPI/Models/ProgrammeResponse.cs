namespace BhoomiBondAPI.Models
{
    public class ProgrammeResponse
    {
        public int ProgrammeId { get; set; }

        public int NGOUserId { get; set; }

        public string NGOName { get; set; } = string.Empty;

        public string ProgrammeName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}