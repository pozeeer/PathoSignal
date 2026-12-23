using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PathoSignal.Models;

/// <summary>Supertype of the Bacteria / Virus specialization (total, disjoint).</summary>
[Table("Pathogen")]
public class Pathogen : ITimestamped
{
    public static readonly string[] Types = { "Bacteria", "Virus" };

    [Key]
    public int PathogenID { get; set; }

    [Required, StringLength(120)]
    public string PathogenName { get; set; } = "";

    /// <summary>Discriminator: 'Bacteria' or 'Virus' (CHECK constraint in the database).</summary>
    [Required, StringLength(8), Unicode(false)]
    public string PathogenType { get; set; } = "Virus";

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Bacteria? Bacteria { get; set; }
    public Virus? Virus { get; set; }
    public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
    public ICollection<RegionalAlert> RegionalAlerts { get; set; } = new List<RegionalAlert>();
}
