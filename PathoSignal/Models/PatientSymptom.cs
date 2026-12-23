using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

/// <summary>
/// Weak entity owned by MedicalVisit.
/// Composite primary key (VisitID, SymptomNo) - configured in PathoSignalContext.
/// SymptomNo is the partial key: 1, 2, 3 ... inside one visit (NOT an identity column).
/// </summary>
[Table("PatientSymptom")]
public class PatientSymptom : ITimestamped
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a visit.")]
    public int VisitID { get; set; }

    public int SymptomNo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a symptom.")]
    public int SymptomID { get; set; }

    /// <summary>TINYINT in SQL Server = byte in C#. CHECK: 1-5.</summary>
    [Range(1, 5, ErrorMessage = "Severity must be between 1 and 5.")]
    public byte Severity { get; set; } = 1;

    [Range(0, 3650, ErrorMessage = "Duration must be 0 or more days.")]
    public int DurationDays { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public MedicalVisit? Visit { get; set; }
    public Symptom? Symptom { get; set; }
}
