using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AdmissionForm.Models
{
    public class TransportDetails
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100)]
        public string? BusRoute { get; set; }

        [StringLength(100)]
        public string? BusStop { get; set; }

        [StringLength(100)]
        public string? BusNo { get; set; }

        [StringLength(100)]
        public string? BusTime { get; set; }
        public int AdmissionRecordsId { get; set; }
        public AdmissionRecords? AdmissionRecords { get; set; }
    }
}