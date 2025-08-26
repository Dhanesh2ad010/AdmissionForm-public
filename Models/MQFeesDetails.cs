using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class MQFeesDetails
    {
        public int ID { get; set; }

        [StringLength(100)]
        public string Year { get; set; } = string.Empty;

        [StringLength(50)]
        public string Department { get; set; } = string.Empty;

        [StringLength(50)]
        public string TuitionFees { get; set; } = string.Empty;

        [StringLength(50)]
        public string CoExtraCurricularFees { get; set; } = string.Empty;

        [StringLength(50)]
        public string DevelopmentFees { get; set; } = string.Empty;

        [StringLength(50)]
        public string LearningMaterialsPlatformUniformFees { get; set; } = string.Empty;

        [StringLength(50)]
        public string CautionDeposit { get; set; }= string.Empty;

        [StringLength(50)]
        public string? Hostel { get; set; } = null;

        [StringLength(50)]
        public string? DayScholar { get; set; } = null;
    }
}