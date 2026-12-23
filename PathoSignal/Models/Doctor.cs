using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

[Table("Doctor")]
public class Doctor : ITimestamped
{
    [Key]
    public int DoctorID { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Required, StringLength(100)]
    public string Specialty { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<MedicalVisit> MedicalVisits { get; set; } = new List<MedicalVisit>();
}
