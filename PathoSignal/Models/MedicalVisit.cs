using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

/// <summary>Central table: connects Patient and Doctor with symptoms, lab tests and diagnoses.</summary>
[Table("MedicalVisit")]
public class MedicalVisit : ITimestamped
{
    [Key]
    public int VisitID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient.")]
    public int PatientID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor.")]
    public int DoctorID { get; set; }

    public DateTime VisitDate { get; set; } = DateTime.Now;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public ICollection<PatientSymptom> PatientSymptoms { get; set; } = new List<PatientSymptom>();
    public ICollection<LabTest> LabTests { get; set; } = new List<LabTest>();
    public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();

    /// <summary>Short text for dropdown lists, e.g. "#3 - Ayse Kaya - 21.12.2026".</summary>
    [NotMapped]
    public string DisplayName => $"#{VisitID} - {Patient?.FullName} - {VisitDate:dd.MM.yyyy}";
}
