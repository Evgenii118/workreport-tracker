using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkReportTracker.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsArchived { get; set; }

    public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();

    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();

    [NotMapped]
    public int ActiveTaskCount { get; set; }

    [NotMapped]
    public int CompletedTaskCount { get; set; }

    [NotMapped]
    public int TotalTrackedMinutes { get; set; }

    [NotMapped]
    public string StatusLabel => IsArchived ? "Архив" : "Активен";

    [NotMapped]
    public string TotalHoursLabel => $"{TotalTrackedMinutes / 60d:0.##}";
}
