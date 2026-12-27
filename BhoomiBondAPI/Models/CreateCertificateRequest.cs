
namespace BhoomiBondAPI.Models
{
    public class CreateCertificateRequest
    {
        public int? ActivityId { get; set; }
        public string CertificateName { get; set; } = string.Empty;
        public string? CertificateNumber { get; set; }
    }
}
