using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using WorkReportTracker.Models;
using WorkReportTracker.Services;

namespace WorkReportTracker.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly AppDbContextFactory _dbFactory;
    private readonly ReportExportService _reportExportService;
    private readonly BackupService _backupService;
    private readonly AppDataPaths _paths;
    private readonly DispatcherTimer _uiTimer;
    private ActiveTimerSession? _activeTimerSession;

    public MainViewModel(
        AppDbContextFactory dbFactory,
        ReportExportService reportExportService,
        BackupService backupService,
        AppDataPaths paths)
    {
        _dbFactory = dbFactory;
        _reportExportService = reportExportService;
        _backupService = backupService;
        _paths = paths;

        Projects = new ObservableCollection<Project>();
        Tasks = new ObservableCollection<WorkTask>();
        TodayEntries = new ObservableCollection<TimeEntry>();
        ReportRows = new ObservableCollection<ReportRow>();

        TaskStatuses = Enum.GetValues<WorkTaskStatus>().ToList();
        TaskPriorities = Enum.GetValues<WorkTaskPriority>().ToList();

        StatusFilterOptions = new ObservableCollection<ReportStatusFilterOption>
        {
            new() { Label = "Все статусы", Value = null },
            new() { Label = "Новая", Value = WorkTaskStatus.New },
            new() { Label = "В работе", Value = WorkTaskStatus.InProgress },
            new() { Label = "Выполнена", Value = WorkTaskStatus.Completed },
            new() { Label = "Отложена", Value = WorkTaskStatus.Deferred },
            new() { Label = "Отменена", Value = WorkTaskStatus.Cancelled }
        };

        PaidFilterOptions = new ObservableCollection<PaidFilterOption>
        {
            new() { Label = "Все записи", Value = PaidFilterMode.All },
            new() { Label = "Только оплаченные", Value = PaidFilterMode.PaidOnly },
            new() { Label = "Только неоплаченные", Value = PaidFilterMode.UnpaidOnly }
        };

        SelectedReportStatusFilter = StatusFilterOptions.First();
        SelectedTaskStatusFilter = StatusFilterOptions.First();
        SelectedPaidFilter = PaidFilterOptions.First();

        ManualDate = DateTime.Today;
        ReportFrom = DateTime.Today.AddDays(-7);
        ReportTo = DateTime.Today;
        CurrentDateText = DateTime.Today.ToString("D", new CultureInfo("ru-RU"));
        TimerDisplay = "00:00:00";
        TimerStatus = "Таймер не запущен";
        StatusMessage = "Готово к работе";

        _uiTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _uiTimer.Tick += (_, _) => RefreshTimerDisplay();
    }

    public ObservableCollection<Project> Projects { get; }

    public ObservableCollection<WorkTask> Tasks { get; }

    public ObservableCollection<TimeEntry> TodayEntries { get; }

    public ObservableCollection<ReportRow> ReportRows { get; }

    public IReadOnlyList<WorkTaskStatus> TaskStatuses { get; }

    public IReadOnlyList<WorkTaskPriority> TaskPriorities { get; }

    public ObservableCollection<ReportStatusFilterOption> StatusFilterOptions { get; }

    public ObservableCollection<PaidFilterOption> PaidFilterOptions { get; }

    [ObservableProperty]
    private string currentDateText = string.Empty;

    [ObservableProperty]
    private string timerDisplay = "00:00:00";

    [ObservableProperty]
    private string timerStatus = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private string currentWorkDescription = string.Empty;

    [ObservableProperty]
    private string todayTotalHoursText = "0";

    [ObservableProperty]
    private string reportTotalHoursText = "0";

    [ObservableProperty]
    private string reportBillableHoursText = "0";

    [ObservableProperty]
    private string reportAmountText = "0";

    [ObservableProperty]
    private bool isTimerActive;

    [ObservableProperty]
    private bool isTimerPaused;

    public bool CanStartTimer => !IsTimerActive;

    public bool CanPauseTimer => IsTimerActive && !IsTimerPaused;

    public bool CanResumeTimer => IsTimerActive && IsTimerPaused;

    public bool CanFinishTimer => IsTimerActive;

    [ObservableProperty]
    private Project? selectedProject;

    [ObservableProperty]
    private string projectName = string.Empty;

    [ObservableProperty]
    private string projectClientName = string.Empty;

    [ObservableProperty]
    private string projectDescription = string.Empty;

    [ObservableProperty]
    private bool projectIsArchived;

    [ObservableProperty]
    private WorkTask? selectedTask;

    [ObservableProperty]
    private Project? selectedTaskProject;

    [ObservableProperty]
    private string taskTitle = string.Empty;

    [ObservableProperty]
    private string taskDescription = string.Empty;

    [ObservableProperty]
    private WorkTaskStatus taskStatus = WorkTaskStatus.New;

    [ObservableProperty]
    private WorkTaskPriority taskPriority = WorkTaskPriority.Normal;

    [ObservableProperty]
    private string taskPlannedHours = string.Empty;

    [ObservableProperty]
    private Project? timerProject;

    [ObservableProperty]
    private WorkTask? timerTask;

    [ObservableProperty]
    private Project? manualProject;

    [ObservableProperty]
    private WorkTask? manualTask;

    [ObservableProperty]
    private DateTime manualDate;

    [ObservableProperty]
    private string manualStartTime = string.Empty;

    [ObservableProperty]
    private string manualEndTime = string.Empty;

    [ObservableProperty]
    private string manualDurationHours = string.Empty;

    [ObservableProperty]
    private string manualDescription = string.Empty;

    [ObservableProperty]
    private string manualResult = string.Empty;

    [ObservableProperty]
    private bool manualIsBillable = true;

    [ObservableProperty]
    private bool manualIsPaid;

    [ObservableProperty]
    private DateTime reportFrom;

    [ObservableProperty]
    private DateTime reportTo;

    [ObservableProperty]
    private Project? reportProject;

    [ObservableProperty]
    private WorkTask? reportTask;

    [ObservableProperty]
    private ReportStatusFilterOption? selectedReportStatusFilter;

    [ObservableProperty]
    private bool reportBillableOnly;

    [ObservableProperty]
    private PaidFilterOption? selectedPaidFilter;

    [ObservableProperty]
    private Project? taskFilterProject;

    [ObservableProperty]
    private ReportStatusFilterOption? selectedTaskStatusFilter;

    [ObservableProperty]
    private decimal hourlyRate;

    [ObservableProperty]
    private string currency = "RUB";

    [ObservableProperty]
    private string defaultExportFolder = string.Empty;

    [ObservableProperty]
    private bool autoStartWithWindows;

    [ObservableProperty]
    private int timerReminderHours = 8;

    [ObservableProperty]
    private bool remindIfNoEntriesAtEndOfDay = true;

    [ObservableProperty]
    private bool backupOnStartup = true;

    [ObservableProperty]
    private int selectedSectionIndex;

    public string DatabasePath => _paths.DatabasePath;

    public bool HasProjects => Projects.Count > 0;

    public bool HasTasks => Tasks.Count > 0;

    public string DashboardSetupHint =>
        !HasProjects
            ? "Сначала создайте первый проект. После этого можно будет добавить задачу и запустить таймер."
            : !HasTasks
                ? "Проект уже есть. Теперь создайте первую задачу, чтобы активировать рабочий сценарий."
                : "Выберите проект и задачу, затем нажмите Старт.";

    public async Task InitializeAsync()
    {
        await LoadSettingsAsync();

        if (BackupOnStartup)
        {
            try
            {
                await _backupService.CreateBackupAsync();
            }
            catch
            {
                // Startup backup is best-effort to avoid blocking the app.
            }
        }

        await ReloadProjectsAsync();
        await ReloadTasksAsync();
        await ReloadTodayEntriesAsync();
        await ReloadReportAsync();
        await RestoreTimerAsync();

        if (!HasProjects)
        {
            StatusMessage = "Начните с создания первого проекта.";
        }
        else if (!HasTasks)
        {
            StatusMessage = "Создайте первую задачу для выбранного проекта.";
        }
    }

    public async Task SaveProjectAsync()
    {
        if (string.IsNullOrWhiteSpace(ProjectName))
        {
            throw new InvalidOperationException("Укажите название проекта.");
        }

        await using var db = _dbFactory.CreateDbContext();
        if (SelectedProject is null)
        {
            db.Projects.Add(new Project
            {
                Name = ProjectName.Trim(),
                ClientName = ProjectClientName.Trim(),
                Description = ProjectDescription.Trim(),
                IsArchived = ProjectIsArchived
            });
        }
        else
        {
            var entity = await db.Projects.FirstAsync(x => x.Id == SelectedProject.Id);
            entity.Name = ProjectName.Trim();
            entity.ClientName = ProjectClientName.Trim();
            entity.Description = ProjectDescription.Trim();
            entity.IsArchived = ProjectIsArchived;
        }

        await db.SaveChangesAsync();
        await ReloadProjectsAsync();
        await ReloadTasksAsync();
        ResetProjectForm();
        StatusMessage = "Проект сохранен.";
    }

    public void ResetProjectForm()
    {
        SelectedProject = null;
        ProjectName = string.Empty;
        ProjectClientName = string.Empty;
        ProjectDescription = string.Empty;
        ProjectIsArchived = false;
        StatusMessage = "Форма проекта очищена. Укажите название и нажмите Сохранить.";
    }

    public async Task ArchiveSelectedProjectAsync()
    {
        if (SelectedProject is null)
        {
            throw new InvalidOperationException("Выберите проект для архивирования.");
        }

        await using var db = _dbFactory.CreateDbContext();
        var entity = await db.Projects.FirstAsync(x => x.Id == SelectedProject.Id);
        entity.IsArchived = true;
        await db.SaveChangesAsync();

        await ReloadProjectsAsync();
        StatusMessage = "Проект отправлен в архив.";
    }

    public async Task SaveTaskAsync()
    {
        if (SelectedTaskProject is null)
        {
            throw new InvalidOperationException("Выберите проект для задачи.");
        }

        if (string.IsNullOrWhiteSpace(TaskTitle))
        {
            throw new InvalidOperationException("Укажите название задачи.");
        }

        int? plannedMinutes = null;
        if (!string.IsNullOrWhiteSpace(TaskPlannedHours))
        {
            plannedMinutes = ConvertHoursStringToMinutes(TaskPlannedHours);
        }

        await using var db = _dbFactory.CreateDbContext();
        if (SelectedTask is null)
        {
            db.Tasks.Add(new WorkTask
            {
                ProjectId = SelectedTaskProject.Id,
                Title = TaskTitle.Trim(),
                Description = TaskDescription.Trim(),
                Priority = TaskPriority,
                Status = TaskStatus,
                PlannedMinutes = plannedMinutes
            });
        }
        else
        {
            var entity = await db.Tasks.FirstAsync(x => x.Id == SelectedTask.Id);
            entity.ProjectId = SelectedTaskProject.Id;
            entity.Title = TaskTitle.Trim();
            entity.Description = TaskDescription.Trim();
            entity.Priority = TaskPriority;
            entity.Status = TaskStatus;
            entity.PlannedMinutes = plannedMinutes;
            entity.CompletedAt = TaskStatus == WorkTaskStatus.Completed ? entity.CompletedAt ?? DateTime.Now : null;
        }

        await db.SaveChangesAsync();
        await ReloadTasksAsync();
        await ReloadProjectsAsync();
        ResetTaskForm();
        StatusMessage = "Задача сохранена.";
    }

    public void ResetTaskForm()
    {
        SelectedTask = null;
        SelectedTaskProject = null;
        TaskTitle = string.Empty;
        TaskDescription = string.Empty;
        TaskStatus = WorkTaskStatus.New;
        TaskPriority = WorkTaskPriority.Normal;
        TaskPlannedHours = string.Empty;
        StatusMessage = "Форма задачи очищена. Выберите проект и нажмите Сохранить.";
    }

    public async Task StartTimerAsync()
    {
        if (TimerProject is null)
        {
            throw new InvalidOperationException("Выберите проект перед запуском таймера.");
        }

        if (TimerTask is null)
        {
            throw new InvalidOperationException("Выберите задачу перед запуском таймера.");
        }

        await using var db = _dbFactory.CreateDbContext();
        var existing = await db.ActiveTimerSessions.FirstOrDefaultAsync();
        if (existing is not null)
        {
            throw new InvalidOperationException("Уже есть активный таймер. Сначала завершите или отмените его.");
        }

        var timer = new ActiveTimerSession
        {
            ProjectId = TimerProject.Id,
            TaskId = TimerTask.Id,
            StartedAt = DateTime.Now,
            CurrentWorkDescription = CurrentWorkDescription.Trim()
        };

        db.ActiveTimerSessions.Add(timer);

        var task = await db.Tasks.FirstAsync(x => x.Id == TimerTask.Id);
        if (task.Status == WorkTaskStatus.New || task.Status == WorkTaskStatus.Deferred)
        {
            task.Status = WorkTaskStatus.InProgress;
        }

        await db.SaveChangesAsync();

        _activeTimerSession = timer;
        IsTimerActive = true;
        IsTimerPaused = false;
        TimerStatus = $"В работе: {TimerTask.Title}";
        RefreshTimerDisplay();
        _uiTimer.Start();
        await ReloadTasksAsync();
        StatusMessage = "Таймер запущен.";
    }

    public async Task PauseTimerAsync()
    {
        if (_activeTimerSession is null)
        {
            throw new InvalidOperationException("Нет активного таймера.");
        }

        if (_activeTimerSession.IsPaused)
        {
            return;
        }

        await using var db = _dbFactory.CreateDbContext();
        var session = await db.ActiveTimerSessions.FirstAsync();
        session.IsPaused = true;
        session.PausedAt = DateTime.Now;
        session.CurrentWorkDescription = CurrentWorkDescription.Trim();
        await db.SaveChangesAsync();

        _activeTimerSession = session;
        IsTimerPaused = true;
        TimerStatus = "Таймер на паузе";
        RefreshTimerDisplay();
        StatusMessage = "Таймер поставлен на паузу.";
    }

    public async Task ResumeTimerAsync()
    {
        if (_activeTimerSession is null)
        {
            throw new InvalidOperationException("Нет активного таймера.");
        }

        if (!_activeTimerSession.IsPaused || !_activeTimerSession.PausedAt.HasValue)
        {
            return;
        }

        await using var db = _dbFactory.CreateDbContext();
        var session = await db.ActiveTimerSessions.FirstAsync();
        var pausedAt = session.PausedAt ?? DateTime.Now;
        session.PausedSeconds += (int)Math.Round((DateTime.Now - pausedAt).TotalSeconds);
        session.PausedAt = null;
        session.IsPaused = false;
        session.CurrentWorkDescription = CurrentWorkDescription.Trim();
        await db.SaveChangesAsync();

        _activeTimerSession = session;
        IsTimerPaused = false;
        TimerStatus = $"В работе: {TimerTask?.Title ?? "задача"}";
        RefreshTimerDisplay();
        StatusMessage = "Таймер продолжен.";
    }

    public async Task CancelTimerAsync()
    {
        if (_activeTimerSession is null)
        {
            throw new InvalidOperationException("Нет активного таймера.");
        }

        await using var db = _dbFactory.CreateDbContext();
        var session = await db.ActiveTimerSessions.FirstAsync();
        db.ActiveTimerSessions.Remove(session);
        await db.SaveChangesAsync();

        _activeTimerSession = null;
        IsTimerActive = false;
        IsTimerPaused = false;
        TimerDisplay = "00:00:00";
        TimerStatus = "Таймер отменен";
        _uiTimer.Stop();
        StatusMessage = "Активная запись отменена.";
    }

    public async Task CompleteTimerAsync(CompleteTimerInput input)
    {
        if (_activeTimerSession is null)
        {
            throw new InvalidOperationException("Нет активного таймера.");
        }

        await using var db = _dbFactory.CreateDbContext();
        var session = await db.ActiveTimerSessions.FirstAsync();
        var task = await db.Tasks.FirstAsync(x => x.Id == session.TaskId);
        var endTime = session.IsPaused && session.PausedAt.HasValue ? session.PausedAt.Value : DateTime.Now;
        var durationMinutes = (int)Math.Round(GetElapsed(session, endTime).TotalMinutes);

        if (durationMinutes <= 0)
        {
            throw new InvalidOperationException("Длительность записи не может быть равна нулю.");
        }

        db.TimeEntries.Add(new TimeEntry
        {
            ProjectId = session.ProjectId,
            TaskId = session.TaskId,
            WorkDate = session.StartedAt.Date,
            StartTime = session.StartedAt,
            EndTime = endTime,
            DurationMinutes = durationMinutes,
            WorkDescription = string.IsNullOrWhiteSpace(input.WorkDescription)
                ? session.CurrentWorkDescription.Trim()
                : input.WorkDescription.Trim(),
            Result = input.Result.Trim(),
            IsBillable = input.IsBillable,
            UpdatedAt = DateTime.Now
        });

        if (input.MarkTaskAsCompleted)
        {
            task.Status = WorkTaskStatus.Completed;
            task.CompletedAt = DateTime.Now;
        }

        db.ActiveTimerSessions.Remove(session);
        await db.SaveChangesAsync();

        _activeTimerSession = null;
        IsTimerActive = false;
        IsTimerPaused = false;
        TimerDisplay = "00:00:00";
        TimerStatus = "Таймер завершен";
        _uiTimer.Stop();

        await ReloadTasksAsync();
        await ReloadProjectsAsync();
        await ReloadTodayEntriesAsync();
        await ReloadReportAsync();
        StatusMessage = "Запись времени сохранена.";
    }

    public async Task AddManualEntryAsync()
    {
        if (ManualProject is null)
        {
            throw new InvalidOperationException("Выберите проект.");
        }

        if (ManualTask is null)
        {
            throw new InvalidOperationException("Выберите задачу.");
        }

        var (startTime, endTime, durationMinutes) = ResolveManualEntryTime();
        if (durationMinutes <= 0)
        {
            throw new InvalidOperationException("Длительность записи должна быть больше нуля.");
        }

        await using var db = _dbFactory.CreateDbContext();
        db.TimeEntries.Add(new TimeEntry
        {
            ProjectId = ManualProject.Id,
            TaskId = ManualTask.Id,
            WorkDate = ManualDate.Date,
            StartTime = startTime,
            EndTime = endTime,
            DurationMinutes = durationMinutes,
            WorkDescription = ManualDescription.Trim(),
            Result = ManualResult.Trim(),
            IsBillable = ManualIsBillable,
            IsPaid = ManualIsPaid,
            UpdatedAt = DateTime.Now
        });

        await db.SaveChangesAsync();
        await ReloadTodayEntriesAsync();
        await ReloadProjectsAsync();
        await ReloadTasksAsync();
        await ReloadReportAsync();
        ResetManualEntryForm();
        StatusMessage = "Ручная запись времени добавлена.";
    }

    public void ResetManualEntryForm()
    {
        ManualProject = null;
        ManualTask = null;
        ManualDate = DateTime.Today;
        ManualStartTime = string.Empty;
        ManualEndTime = string.Empty;
        ManualDurationHours = string.Empty;
        ManualDescription = string.Empty;
        ManualResult = string.Empty;
        ManualIsBillable = true;
        ManualIsPaid = false;
    }

    public async Task ReloadReportAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var query = db.TimeEntries
            .AsNoTracking()
            .Include(x => x.Project)
            .Include(x => x.Task)
            .Where(x => x.WorkDate >= ReportFrom.Date && x.WorkDate <= ReportTo.Date);

        if (ReportProject is not null)
        {
            query = query.Where(x => x.ProjectId == ReportProject.Id);
        }

        if (ReportTask is not null)
        {
            query = query.Where(x => x.TaskId == ReportTask.Id);
        }

        if (SelectedReportStatusFilter?.Value is not null)
        {
            query = query.Where(x => x.Task != null && x.Task.Status == SelectedReportStatusFilter.Value);
        }

        if (ReportBillableOnly)
        {
            query = query.Where(x => x.IsBillable);
        }

        if (SelectedPaidFilter?.Value == PaidFilterMode.PaidOnly)
        {
            query = query.Where(x => x.IsPaid);
        }
        else if (SelectedPaidFilter?.Value == PaidFilterMode.UnpaidOnly)
        {
            query = query.Where(x => !x.IsPaid);
        }

        var entries = await query
            .OrderBy(x => x.WorkDate)
            .ThenBy(x => x.StartTime)
            .ToListAsync();

        var rows = entries
            .Select((entry, index) => new ReportRow
            {
                Number = index + 1,
                Date = entry.WorkDate,
                ProjectName = entry.Project?.Name ?? string.Empty,
                TaskTitle = entry.Task?.Title ?? string.Empty,
                WorkDescription = entry.WorkDescription,
                Result = entry.Result,
                DurationMinutes = entry.DurationMinutes,
                IsBillable = entry.IsBillable,
                IsPaid = entry.IsPaid
            })
            .ToList();

        ReportRows.Clear();
        foreach (var row in rows)
        {
            ReportRows.Add(row);
        }

        var totalHours = rows.Sum(x => x.DurationMinutes) / 60d;
        var billableHours = rows.Where(x => x.IsBillable).Sum(x => x.DurationMinutes) / 60d;
        var amount = HourlyRate * (decimal)billableHours;

        ReportTotalHoursText = $"{totalHours:0.##}";
        ReportBillableHoursText = $"{billableHours:0.##}";
        ReportAmountText = $"{amount:0.##} {Currency}";
    }

    public async Task ExportReportExcelAsync(string filePath)
    {
        await _reportExportService.ExportExcelAsync(
            filePath,
            ReportRows.ToList(),
            ReportFrom,
            ReportTo,
            ReportProject?.Name ?? "Все проекты",
            HourlyRate,
            Currency);

        StatusMessage = "Excel-отчет сохранен.";
    }

    public async Task ExportReportCsvAsync(string filePath)
    {
        await _reportExportService.ExportCsvAsync(filePath, ReportRows.ToList());
        StatusMessage = "CSV-отчет сохранен.";
    }

    public void NavigateToSection(int index)
    {
        SelectedSectionIndex = index;
    }

    public void ResetTaskFilters()
    {
        TaskFilterProject = null;
        SelectedTaskStatusFilter = StatusFilterOptions.First();
    }

    public void ResetReportFilters()
    {
        ReportFrom = DateTime.Today.AddDays(-7);
        ReportTo = DateTime.Today;
        ReportProject = null;
        ReportTask = null;
        SelectedReportStatusFilter = StatusFilterOptions.First();
        SelectedPaidFilter = PaidFilterOptions.First();
        ReportBillableOnly = false;
    }

    public async Task SaveSettingsAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var settings = await db.Settings.FirstAsync();
        settings.HourlyRate = HourlyRate;
        settings.Currency = Currency.Trim();
        settings.DefaultExportFolder = DefaultExportFolder.Trim();
        settings.AutoStartWithWindows = AutoStartWithWindows;
        settings.TimerReminderHours = TimerReminderHours;
        settings.RemindIfNoEntriesAtEndOfDay = RemindIfNoEntriesAtEndOfDay;
        settings.BackupOnStartup = BackupOnStartup;
        await db.SaveChangesAsync();
        StatusMessage = "Настройки сохранены.";
    }

    public async Task<string> CreateBackupAsync()
    {
        var backupPath = await _backupService.CreateBackupAsync();
        StatusMessage = "Резервная копия создана.";
        return backupPath;
    }

    public bool HasActiveTimer() => _activeTimerSession is not null;

    private async Task LoadSettingsAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var settings = await db.Settings.AsNoTracking().FirstAsync();
        HourlyRate = settings.HourlyRate;
        Currency = settings.Currency;
        DefaultExportFolder = settings.DefaultExportFolder;
        AutoStartWithWindows = settings.AutoStartWithWindows;
        TimerReminderHours = settings.TimerReminderHours;
        RemindIfNoEntriesAtEndOfDay = settings.RemindIfNoEntriesAtEndOfDay;
        BackupOnStartup = settings.BackupOnStartup;
    }

    private async Task ReloadProjectsAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var projects = await db.Projects
            .AsNoTracking()
            .OrderBy(x => x.IsArchived)
            .ThenBy(x => x.Name)
            .Select(project => new Project
            {
                Id = project.Id,
                Name = project.Name,
                ClientName = project.ClientName,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                IsArchived = project.IsArchived,
                ActiveTaskCount = db.Tasks.Count(task =>
                    task.ProjectId == project.Id &&
                    task.Status != WorkTaskStatus.Completed &&
                    task.Status != WorkTaskStatus.Cancelled),
                CompletedTaskCount = db.Tasks.Count(task =>
                    task.ProjectId == project.Id &&
                    task.Status == WorkTaskStatus.Completed),
                TotalTrackedMinutes = db.TimeEntries.Where(entry => entry.ProjectId == project.Id)
                    .Sum(entry => (int?)entry.DurationMinutes) ?? 0
            })
            .ToListAsync();

        Projects.Clear();
        foreach (var project in projects)
        {
            Projects.Add(project);
        }

        OnPropertyChanged(nameof(HasProjects));
        OnPropertyChanged(nameof(DashboardSetupHint));
    }

    public async Task ReloadTasksAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var query = db.Tasks
            .AsNoTracking()
            .Include(x => x.Project)
            .AsQueryable();

        if (TaskFilterProject is not null)
        {
            query = query.Where(x => x.ProjectId == TaskFilterProject.Id);
        }

        if (SelectedTaskStatusFilter?.Value is not null)
        {
            query = query.Where(x => x.Status == SelectedTaskStatusFilter.Value);
        }

        var tasks = await query
            .OrderBy(x => x.Status)
            .ThenByDescending(x => x.Priority)
            .ThenBy(x => x.CreatedAt)
            .Select(task => new WorkTask
            {
                Id = task.Id,
                ProjectId = task.ProjectId,
                Project = task.Project,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                PlannedMinutes = task.PlannedMinutes,
                CreatedAt = task.CreatedAt,
                CompletedAt = task.CompletedAt,
                ActualMinutes = db.TimeEntries.Where(entry => entry.TaskId == task.Id)
                    .Sum(entry => (int?)entry.DurationMinutes) ?? 0
            })
            .ToListAsync();

        Tasks.Clear();
        foreach (var task in tasks)
        {
            Tasks.Add(task);
        }

        OnPropertyChanged(nameof(HasTasks));
        OnPropertyChanged(nameof(DashboardSetupHint));
    }

    private async Task ReloadTodayEntriesAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var entries = await db.TimeEntries
            .AsNoTracking()
            .Include(x => x.Project)
            .Include(x => x.Task)
            .Where(x => x.WorkDate == DateTime.Today)
            .OrderByDescending(x => x.StartTime ?? x.CreatedAt)
            .ToListAsync();

        TodayEntries.Clear();
        foreach (var entry in entries)
        {
            TodayEntries.Add(entry);
        }

        TodayTotalHoursText = $"{entries.Sum(x => x.DurationMinutes) / 60d:0.##}";
    }

    private async Task RestoreTimerAsync()
    {
        await using var db = _dbFactory.CreateDbContext();
        var session = await db.ActiveTimerSessions
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (session is null)
        {
            _activeTimerSession = null;
            IsTimerActive = false;
            IsTimerPaused = false;
            return;
        }

        _activeTimerSession = session;
        TimerProject = Projects.FirstOrDefault(x => x.Id == session.ProjectId);
        TimerTask = Tasks.FirstOrDefault(x => x.Id == session.TaskId);
        CurrentWorkDescription = session.CurrentWorkDescription;
        IsTimerActive = true;
        IsTimerPaused = session.IsPaused;
        TimerStatus = session.IsPaused
            ? "Таймер восстановлен в состоянии паузы"
            : $"Таймер восстановлен: {TimerTask?.Title ?? "задача"}";

        RefreshTimerDisplay();
        _uiTimer.Start();
        StatusMessage = "Активный таймер восстановлен после перезапуска.";
    }

    private void RefreshTimerDisplay()
    {
        if (_activeTimerSession is null)
        {
            TimerDisplay = "00:00:00";
            return;
        }

        var now = _activeTimerSession.IsPaused && _activeTimerSession.PausedAt.HasValue
            ? _activeTimerSession.PausedAt.Value
            : DateTime.Now;

        var elapsed = GetElapsed(_activeTimerSession, now);
        TimerDisplay = elapsed.ToString(@"hh\:mm\:ss");

        if (TimerReminderHours > 0 && elapsed.TotalHours >= TimerReminderHours)
        {
            StatusMessage = $"Таймер работает дольше {TimerReminderHours} ч. Проверьте запись.";
        }
    }

    private static TimeSpan GetElapsed(ActiveTimerSession session, DateTime now)
    {
        var paused = TimeSpan.FromSeconds(session.PausedSeconds);
        if (session.IsPaused && session.PausedAt.HasValue)
        {
            return session.PausedAt.Value - session.StartedAt - paused;
        }

        return now - session.StartedAt - paused;
    }

    private (DateTime? startTime, DateTime? endTime, int durationMinutes) ResolveManualEntryTime()
    {
        if (!string.IsNullOrWhiteSpace(ManualStartTime) && !string.IsNullOrWhiteSpace(ManualEndTime))
        {
            if (!TimeOnly.TryParse(ManualStartTime, out var start))
            {
                throw new InvalidOperationException("Неверный формат времени начала.");
            }

            if (!TimeOnly.TryParse(ManualEndTime, out var end))
            {
                throw new InvalidOperationException("Неверный формат времени окончания.");
            }

            var startDateTime = ManualDate.Date + start.ToTimeSpan();
            var endDateTime = ManualDate.Date + end.ToTimeSpan();
            if (endDateTime <= startDateTime)
            {
                throw new InvalidOperationException("Время окончания должно быть позже времени начала.");
            }

            return (startDateTime, endDateTime, (int)Math.Round((endDateTime - startDateTime).TotalMinutes));
        }

        if (string.IsNullOrWhiteSpace(ManualDurationHours))
        {
            throw new InvalidOperationException("Укажите длительность либо начало и окончание.");
        }

        var minutes = ConvertHoursStringToMinutes(ManualDurationHours);
        return (null, null, minutes);
    }

    private static int ConvertHoursStringToMinutes(string hoursValue)
    {
        var normalized = hoursValue.Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var hours))
        {
            throw new InvalidOperationException("Не удалось разобрать длительность.");
        }

        return (int)Math.Round(hours * 60);
    }

    partial void OnSelectedProjectChanged(Project? value)
    {
        if (value is null)
        {
            return;
        }

        ProjectName = value.Name;
        ProjectClientName = value.ClientName;
        ProjectDescription = value.Description;
        ProjectIsArchived = value.IsArchived;
    }

    partial void OnSelectedTaskChanged(WorkTask? value)
    {
        if (value is null)
        {
            return;
        }

        SelectedTaskProject = Projects.FirstOrDefault(x => x.Id == value.ProjectId);
        TaskTitle = value.Title;
        TaskDescription = value.Description;
        TaskStatus = value.Status;
        TaskPriority = value.Priority;
        TaskPlannedHours = value.PlannedMinutes.HasValue
            ? $"{value.PlannedMinutes.Value / 60d:0.##}"
            : string.Empty;
    }

    partial void OnIsTimerActiveChanged(bool value)
    {
        OnPropertyChanged(nameof(CanStartTimer));
        OnPropertyChanged(nameof(CanPauseTimer));
        OnPropertyChanged(nameof(CanResumeTimer));
        OnPropertyChanged(nameof(CanFinishTimer));
    }

    partial void OnIsTimerPausedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanPauseTimer));
        OnPropertyChanged(nameof(CanResumeTimer));
    }
}
