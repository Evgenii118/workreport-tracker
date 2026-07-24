using Microsoft.EntityFrameworkCore;
using WorkReportTracker.Data;

namespace WorkReportTracker.Services;

public class AppDbContextFactory
{
    private readonly AppDataPaths _paths;

    public AppDbContextFactory(AppDataPaths paths)
    {
        _paths = paths;
    }

    public AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={_paths.DatabasePath}")
            .Options;

        return new AppDbContext(options);
    }
}
