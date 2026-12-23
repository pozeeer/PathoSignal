using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PathoSignal.Models;

/// <summary>Table has trigger trg_LabTest_UpdatedAt (declared in PathoSignalContext).</summary>
[Table("LabTest")]
public class LabTest : ITimestamped
{
    public static readonly string[] Statuses = { "Ordered", "InProgress", "Completed", "Cancelled" };

    [Key]
    public int LabTestID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a visit.")]
    public int VisitID { get; set; }

    [Required, StringLength(120)]
    public string TestName { get; set; } = "";

    public DateTime TestDate { get; set; } = DateTime.Now;

    [StringLength(500)]
    public string? TestResult { get; set; }

    [Required, StringLength(12), Unicode(false)]
    public string TestStatus { get; set; } = "Ordered";

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public MedicalVisit? Visit { get; set; }
}
