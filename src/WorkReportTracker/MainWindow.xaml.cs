using System.ComponentModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using WorkReportTracker.ViewModels;
using WorkReportTracker.Views;

namespace WorkReportTracker;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    private async void StartTimer_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.StartTimerAsync());
    }

    private async void PauseTimer_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.PauseTimerAsync());
    }

    private async void ResumeTimer_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.ResumeTimerAsync());
    }

    private async void CancelTimer_Click(object sender, RoutedEventArgs e)
    {
        if (MessageBox.Show(
                "Отменить активную запись времени без сохранения?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        await ExecuteAsync(() => ViewModel.CancelTimerAsync());
    }

    private async void CompleteTimer_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CompleteEntryWindow
        {
            Owner = this
        };

        if (dialog.ShowDialog() != true || dialog.Result is null)
        {
            return;
        }

        await ExecuteAsync(() => ViewModel.CompleteTimerAsync(dialog.Result));
    }

    private void NewProject_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ResetProjectForm();
    }

    private void GoToProjects_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NavigateToSection(1);
        ViewModel.ResetProjectForm();
    }

    private void GoToTasks_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NavigateToSection(2);
        ViewModel.ResetTaskForm();
    }

    private void GoToReports_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NavigateToSection(4);
    }

    private async void SaveProject_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.SaveProjectAsync());
    }

    private async void ArchiveProject_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.ArchiveSelectedProjectAsync());
    }

    private void NewTask_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ResetTaskForm();
    }

    private async void SaveTask_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.SaveTaskAsync());
    }

    private async void ApplyTaskFilters_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.ReloadTasksAsync());
    }

    private async void ResetTaskFilters_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ResetTaskFilters();
        await ExecuteAsync(() => ViewModel.ReloadTasksAsync());
    }

    private async void AddManualEntry_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.AddManualEntryAsync());
    }

    private void ResetManualEntry_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ResetManualEntryForm();
    }

    private async void GenerateReport_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.ReloadReportAsync());
    }

    private async void ResetReportFilters_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ResetReportFilters();
        await ExecuteAsync(() => ViewModel.ReloadReportAsync());
    }

    private async void ExportExcel_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Экспорт отчета в Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = BuildReportFileName("xlsx")
        };
        ApplyDefaultExportDirectory(dialog);

        if (dialog.ShowDialog() == true)
        {
            await ExecuteAsync(() => ViewModel.ExportReportExcelAsync(dialog.FileName));
        }
    }

    private async void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Экспорт отчета в CSV",
            Filter = "CSV (*.csv)|*.csv",
            FileName = BuildReportFileName("csv")
        };
        ApplyDefaultExportDirectory(dialog);

        if (dialog.ShowDialog() == true)
        {
            await ExecuteAsync(() => ViewModel.ExportReportCsvAsync(dialog.FileName));
        }
    }

    private async void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(() => ViewModel.SaveSettingsAsync());
    }

    private async void CreateBackup_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteAsync(async () =>
        {
            var path = await ViewModel.CreateBackupAsync();
            MessageBox.Show(
                $"Резервная копия сохранена:\n{path}",
                "Backup",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        });
    }

    private async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private string BuildReportFileName(string extension)
    {
        var projectName = ViewModel.ReportProject?.Name ?? "Все_проекты";
        foreach (var invalidChar in Path.GetInvalidFileNameChars())
        {
            projectName = projectName.Replace(invalidChar, '_');
        }

        return $"Отчет_работ_{projectName}_{ViewModel.ReportFrom:yyyy-MM-dd}_{ViewModel.ReportTo:yyyy-MM-dd}.{extension}";
    }

    private void ApplyDefaultExportDirectory(FileDialog dialog)
    {
        if (!string.IsNullOrWhiteSpace(ViewModel.DefaultExportFolder) && Directory.Exists(ViewModel.DefaultExportFolder))
        {
            dialog.InitialDirectory = ViewModel.DefaultExportFolder;
        }
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!ViewModel.HasActiveTimer())
        {
            return;
        }

        var result = MessageBox.Show(
            "Сейчас идет активный таймер. Закрыть приложение и восстановить его при следующем запуске?",
            "Активный таймер",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
