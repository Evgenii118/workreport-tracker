namespace WorkReportTracker.Models;

public class CompleteTimerInput
{
    public string WorkDescription { get; set; } = string.Empty;

    public string Result { get; set; } = string.Empty;

    public bool MarkTaskAsCompleted { get; set; }

    public bool IsBillable { get; set; } = true;
}
