using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkReportTracker.Models;

public class WorkTask
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    [Required]
    [MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    public WorkTaskStatus Status { get; set; } = WorkTaskStatus.New;

    public WorkTaskPriority Priority { get; set; } = WorkTaskPriority.Normal;

    public int? PlannedMinutes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? CompletedAt { get; set; }

    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();

    [NotMapped]
    public int ActualMinutes { get; set; }

    [NotMapped]
    public string PlannedHoursLabel => PlannedMinutes.HasValue ? $"{PlannedMinutes.Value / 60d:0.##}" : string.Empty;

    [NotMapped]
    public string ActualHoursLabel => $"{ActualMinutes / 60d:0.##}";
}
