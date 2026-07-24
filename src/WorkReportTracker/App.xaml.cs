using System.Windows;
using WorkReportTracker.Services;
using WorkReportTracker.ViewModels;

namespace WorkReportTracker;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var paths = new AppDataPaths();
        var dbFactory = new AppDbContextFactory(paths);
        var databaseInitializer = new DatabaseInitializer(dbFactory, paths);
        await databaseInitializer.InitializeAsync();

        var reportExportService = new ReportExportService();
        var backupService = new BackupService(paths);
        var viewModel = new MainViewModel(dbFactory, reportExportService, backupService, paths);

        var mainWindow = new MainWindow
        {
            DataContext = viewModel
        };

        MainWindow = mainWindow;
        mainWindow.Show();
        await viewModel.InitializeAsync();
    }
}
