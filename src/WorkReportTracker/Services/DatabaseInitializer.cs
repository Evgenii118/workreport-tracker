using System.IO;
using Microsoft.EntityFrameworkCore;
using WorkReportTracker.Models;

namespace WorkReportTracker.Services;

public class DatabaseInitializer
{
    private readonly AppDbContextFactory _dbFactory;
    private readonly AppDataPaths _paths;

    public DatabaseInitializer(AppDbContextFactory dbFactory, AppDataPaths paths)
    {
        _dbFactory = dbFactory;
        _paths = paths;
    }

    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(_paths.RootDirectory);
        await using var db = _dbFactory.CreateDbContext();
        await db.Database.EnsureCreatedAsync();

        if (!await db.Settings.AnyAsync())
        {
            db.Settings.Add(new AppSettings());
            await db.SaveChangesAsync();
        }
    }
}
