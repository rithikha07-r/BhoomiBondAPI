
namespace BhoomiBondAPI.Models
{
    public class StudentCertificate
    {
        public int CertificateId { get; set; }
        public int StudentUserId { get; set; }
        public int? ActivityId { get; set; }
        public string CertificateName { get; set; } = string.Empty;
        public DateTime? IssuedDate { get; set; }
        public string? CertificateNumber { get; set; }
    }
}
