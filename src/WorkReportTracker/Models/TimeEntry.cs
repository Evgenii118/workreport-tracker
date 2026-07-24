using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkReportTracker.Models;

public class TimeEntry
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    public int TaskId { get; set; }

    public WorkTask? Task { get; set; }

    public DateTime WorkDate { get; set; } = DateTime.Today;

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int DurationMinutes { get; set; }

    [MaxLength(4000)]
    public string WorkDescription { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string Result { get; set; } = string.Empty;

    public bool IsBillable { get; set; } = true;

    public bool IsPaid { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    [NotMapped]
    public string DurationHoursLabel => $"{DurationMinutes / 60d:0.##}";
}
