
namespace BhoomiBondAPI.Models
{
    public class CreateImpactRequest
    {
        public string ImpactTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImpactCategory { get; set; }
        public int? BeneficiariesCount { get; set; }
        public DateTime? ImpactDate { get; set; }
    }
}
