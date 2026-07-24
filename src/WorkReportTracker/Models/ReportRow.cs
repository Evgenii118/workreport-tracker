namespace WorkReportTracker.Models;

public class ReportRow
{
    public int Number { get; set; }

    public DateTime Date { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public string TaskTitle { get; set; } = string.Empty;

    public string WorkDescription { get; set; } = string.Empty;

    public string Result { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public bool IsBillable { get; set; }

    public bool IsPaid { get; set; }

    public string HoursLabel => $"{DurationMinutes / 60d:0.##}";
}
