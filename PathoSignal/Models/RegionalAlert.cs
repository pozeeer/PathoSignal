using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PathoSignal.Models;

/// <summary>Table has trigger trg_Alert_PublicationCheck (declared in PathoSignalContext).</summary>
[Table("RegionalAlert")]
public class RegionalAlert : ITimestamped
{
    public static readonly string[] Statuses = { "Pending", "Approved", "Rejected" };

    [Key]
    public int AlertID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a region.")]
    public int RegionID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a pathogen.")]
    public int PathogenID { get; set; }

    [Column(TypeName = "date")]
    public DateTime AlertDate { get; set; } = DateTime.Today;

    [Range(0, int.MaxValue)]
    public int ThresholdCount { get; set; }

    /// <summary>Snapshot of the case count for the last 7 days at the moment the alert was created.</summary>
    [Range(0, int.MaxValue)]
    public int CaseCount7Days { get; set; }

    [Required, StringLength(12), Unicode(false)]
    public string ReviewStatus { get; set; } = "Pending";

    /// <summary>May be set only when ReviewStatus = 'Approved' (CHECK + trigger).</summary>
    public DateTime? PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Region? Region { get; set; }
    public Pathogen? Pathogen { get; set; }
}
