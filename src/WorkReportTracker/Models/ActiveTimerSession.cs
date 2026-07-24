namespace WorkReportTracker.Models;

public class ActiveTimerSession
{
    public int Id { get; set; } = 1;

    public int ProjectId { get; set; }

    public Project? Project { get; set; }

    public int TaskId { get; set; }

    public WorkTask? Task { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? PausedAt { get; set; }

    public int PausedSeconds { get; set; }

    public bool IsPaused { get; set; }

    public string CurrentWorkDescription { get; set; } = string.Empty;
}
