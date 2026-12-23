using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

[Table("Region")]
public class Region : ITimestamped
{
    [Key]
    public int RegionID { get; set; }

    [Required, StringLength(80)]
    public string City { get; set; } = "";

    [Required, StringLength(80)]
    public string District { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public ICollection<RegionalAlert> RegionalAlerts { get; set; } = new List<RegionalAlert>();

    [NotMapped]
    public string DisplayName => $"{City} / {District}";
}
