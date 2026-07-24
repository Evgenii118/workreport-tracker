using System.IO;

namespace WorkReportTracker.Services;

public class BackupService
{
    private readonly AppDataPaths _paths;

    public BackupService(AppDataPaths paths)
    {
        _paths = paths;
    }

    public Task<string> CreateBackupAsync()
    {
        Directory.CreateDirectory(_paths.BackupDirectory);

        if (!File.Exists(_paths.DatabasePath))
        {
            throw new FileNotFoundException("База данных еще не создана.", _paths.DatabasePath);
        }

        var fileName = $"workreport_backup_{DateTime.Now:yyyy-MM-dd_HH-mm}.db";
        var backupPath = Path.Combine(_paths.BackupDirectory, fileName);
        File.Copy(_paths.DatabasePath, backupPath, overwrite: true);
        return Task.FromResult(backupPath);
    }
}
