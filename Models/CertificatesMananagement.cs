using System;
using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class CertificatesManagement
    {
        [Key]
        public int ID { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [StringLength(100)]
        public string Quota { get; set; } = string.Empty;

        [StringLength(100)]
        public string AdmissionFor { get; set; } = string.Empty;

        public bool TenthMarkSheet { get; set; } = false;
        public DateTime? TenthMarkSheetDate { get; set; }

        public bool EleventhMarkSheet { get; set; } = false;
        public DateTime? EleventhMarkSheetDate { get; set; }

        public bool TwelfthMarkSheet { get; set; } = false;
        public DateTime? TwelfthMarkSheetDate { get; set; }

        public bool TransferCertificate { get; set; } = false;
        public DateTime? TransferCertificateDate { get; set; }

        public bool CommunityCertificate { get; set; } = false;
        public DateTime? CommunityCertificateDate { get; set; }

        public bool FirstYearGraduateCertificate { get; set; } = false;
        public DateTime? FirstYearGraduateCertificateDate { get; set; }

        public bool IncomeCertificate { get; set; } = false;
        public DateTime? IncomeCertificateDate { get; set; }

        public bool MigrationCertificate { get; set; } = false;
        public DateTime? MigrationCertificateDate { get; set; }
    }
}