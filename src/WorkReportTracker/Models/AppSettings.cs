namespace WorkReportTracker.Models;

public class AppSettings
{
    public int Id { get; set; } = 1;

    public decimal HourlyRate { get; set; }

    public string Currency { get; set; } = "RUB";

    public string DefaultExportFolder { get; set; } = string.Empty;

    public bool AutoStartWithWindows { get; set; }

    public int TimerReminderHours { get; set; } = 8;

    public bool RemindIfNoEntriesAtEndOfDay { get; set; } = true;

    public bool BackupOnStartup { get; set; } = true;
}
