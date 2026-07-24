namespace WorkReportTracker.Models;

public class ReportStatusFilterOption
{
    public string Label { get; init; } = string.Empty;

    public WorkTaskStatus? Value { get; init; }
}
