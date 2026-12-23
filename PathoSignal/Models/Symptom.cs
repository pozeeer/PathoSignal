using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

/// <summary>Symptom catalog (fever, cough, ...). Not the symptoms of one patient - see PatientSymptom.</summary>
[Table("Symptom")]
public class Symptom : ITimestamped
{
    [Key]
    public int SymptomID { get; set; }

    [Required, StringLength(100)]
    public string SymptomName { get; set; } = "";

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<PatientSymptom> PatientSymptoms { get; set; } = new List<PatientSymptom>();
}
