using System.IO;

namespace WorkReportTracker.Services;

public class AppDataPaths
{
    public AppDataPaths()
    {
        RootDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WorkReportTracker");

        DatabasePath = Path.Combine(RootDirectory, "workreport.db");
        BackupDirectory = Path.Combine(RootDirectory, "Backups");
    }

    public string RootDirectory { get; }

    public string DatabasePath { get; }

    public string BackupDirectory { get; }
}
