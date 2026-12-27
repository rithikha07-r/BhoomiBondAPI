namespace BhoomiBondAPI.Models
{
    public class NGOApplicationResponse
    {
        public int ApplicationId { get; set; }

        public int StudentUserId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string StudentEmail { get; set; } = string.Empty;

        public string StudentPhone { get; set; } = string.Empty;

        public int ProgrammeId { get; set; }

        public string ProgrammeName { get; set; } = string.Empty;

        public DateTime AppliedDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}