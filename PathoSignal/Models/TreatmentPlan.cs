using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

[Table("TreatmentPlan")]
public class TreatmentPlan : ITimestamped, IValidatableObject
{
    [Key]
    public int PlanID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a diagnosis.")]
    public int DiagnosisID { get; set; }

    [Required, StringLength(2000)]
    public string TreatmentDetails { get; set; } = "";

    [Column(TypeName = "date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Column(TypeName = "date")]
    public DateTime? EndDate { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Diagnosis? Diagnosis { get; set; }

    /// <summary>Same rule as CHECK CK_TreatmentPlan_Dates, shown in the form before saving.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate.HasValue && EndDate.Value < StartDate)
            yield return new ValidationResult("End date cannot be earlier than start date.", new[] { nameof(EndDate) });
    }
}
