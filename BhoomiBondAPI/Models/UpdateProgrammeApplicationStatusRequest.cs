namespace BhoomiBondAPI.Models
{
    public class UpdateProgrammeApplicationStatusRequest
    {
        public int ApplicationId { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}