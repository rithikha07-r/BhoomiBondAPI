namespace BhoomiBondAPI.Models
{
    public class ProgrammeApplicationResponse
    {
        public int ApplicationId { get; set; }

        public int StudentUserId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public int ProgrammeId { get; set; }

        public string ProgrammeName { get; set; } = string.Empty;

        public int NGOUserId { get; set; }

        public string NGOName { get; set; } = string.Empty;

        public DateTime AppliedDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}