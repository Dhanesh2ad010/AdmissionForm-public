using System;
using System.ComponentModel.DataAnnotations;

namespace AdmissionForm.Models
{
    public class TNEASeatMatrix
    {
        [Key]
        public int ID { get; set; }

        [StringLength(100)]
        public string BranchAll { get; set; } = string.Empty;

        public int SeatMatrixYear { get; set; }

        public int OC { get; set; } = 0;

        public int BC { get; set; } = 0;

        public int BCM { get; set; } = 0;

        public int MBC { get; set; } = 0;

        public int SC { get; set; } = 0;

        public int SCA { get; set; } = 0;

        public int ST { get; set; } = 0;

        [StringLength(100)]
        public string Total { get; set; } = string.Empty;

        [StringLength(100)]
        public string SeatMatrixType { get; set; } = string.Empty;
    }
}