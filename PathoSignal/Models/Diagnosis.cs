using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

[Table("Diagnosis")]
public class Diagnosis : ITimestamped
{
    [Key]
    public int DiagnosisID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a visit.")]
    public int VisitID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a pathogen.")]
    public int PathogenID { get; set; }

    [Column(TypeName = "date")]
    public DateTime DiagnosisDate { get; set; } = DateTime.Today;

    [StringLength(1000)]
    public string? DiagnosisNotes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public MedicalVisit? Visit { get; set; }
    public Pathogen? Pathogen { get; set; }
    public ICollection<TreatmentPlan> TreatmentPlans { get; set; } = new List<TreatmentPlan>();

    /// <summary>Short text for dropdown lists.</summary>
    [NotMapped]
    public string DisplayName => $"#{DiagnosisID} - {Visit?.Patient?.FullName} - {Pathogen?.PathogenName}";
}
