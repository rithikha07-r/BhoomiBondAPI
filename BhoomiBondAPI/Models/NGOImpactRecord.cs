
namespace BhoomiBondAPI.Models
{
    public class NGOImpactRecord
    {
        public int ImpactId { get; set; }
        public int NGOUserId { get; set; }
        public string ImpactTitle { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImpactCategory { get; set; }
        public int? BeneficiariesCount { get; set; }
        public DateTime? ImpactDate { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
