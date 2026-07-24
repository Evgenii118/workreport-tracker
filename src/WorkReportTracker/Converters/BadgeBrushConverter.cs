using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using WorkReportTracker.Models;

namespace WorkReportTracker.Converters;

public class BadgeBrushConverter : IValueConverter
{
    private static readonly SolidColorBrush StatusNewBackground = CreateBrush("#EEF4FF");
    private static readonly SolidColorBrush StatusNewForeground = CreateBrush("#2A66D9");
    private static readonly SolidColorBrush StatusInProgressBackground = CreateBrush("#E7FBFB");
    private static readonly SolidColorBrush StatusInProgressForeground = CreateBrush("#0E8F98");
    private static readonly SolidColorBrush StatusCompletedBackground = CreateBrush("#EAF8EE");
    private static readonly SolidColorBrush StatusCompletedForeground = CreateBrush("#2C8B57");
    private static readonly SolidColorBrush StatusDeferredBackground = CreateBrush("#FFF7E8");
    private static readonly SolidColorBrush StatusDeferredForeground = CreateBrush("#AF7B12");
    private static readonly SolidColorBrush StatusCancelledBackground = CreateBrush("#FFF0F0");
    private static readonly SolidColorBrush StatusCancelledForeground = CreateBrush("#C94B4B");

    private static readonly SolidColorBrush PriorityLowBackground = CreateBrush("#F0F5FB");
    private static readonly SolidColorBrush PriorityLowForeground = CreateBrush("#58738D");
    private static readonly SolidColorBrush PriorityNormalBackground = CreateBrush("#EEF4FF");
    private static readonly SolidColorBrush PriorityNormalForeground = CreateBrush("#2E69DE");
    private static readonly SolidColorBrush PriorityHighBackground = CreateBrush("#FFF5E7");
    private static readonly SolidColorBrush PriorityHighForeground = CreateBrush("#B46B10");
    private static readonly SolidColorBrush PriorityUrgentBackground = CreateBrush("#FFF0F0");
    private static readonly SolidColorBrush PriorityUrgentForeground = CreateBrush("#CC4A4A");

    private static readonly SolidColorBrush ProjectActiveBackground = CreateBrush("#EAF8EE");
    private static readonly SolidColorBrush ProjectActiveForeground = CreateBrush("#2C8B57");
    private static readonly SolidColorBrush ProjectArchiveBackground = CreateBrush("#F0F4F8");
    private static readonly SolidColorBrush ProjectArchiveForeground = CreateBrush("#687B90");

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = parameter?.ToString() ?? string.Empty;

        return key switch
        {
            "status-bg" => GetStatusBackground(value),
            "status-fg" => GetStatusForeground(value),
            "priority-bg" => GetPriorityBackground(value),
            "priority-fg" => GetPriorityForeground(value),
            "project-bg" => value is bool archived && archived ? ProjectArchiveBackground : ProjectActiveBackground,
            "project-fg" => value is bool projectArchived && projectArchived ? ProjectArchiveForeground : ProjectActiveForeground,
            _ => Brushes.Transparent
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }

    private static Brush GetStatusBackground(object? value)
    {
        return value switch
        {
            WorkTaskStatus.New => StatusNewBackground,
            WorkTaskStatus.InProgress => StatusInProgressBackground,
            WorkTaskStatus.Completed => StatusCompletedBackground,
            WorkTaskStatus.Deferred => StatusDeferredBackground,
            WorkTaskStatus.Cancelled => StatusCancelledBackground,
            _ => Brushes.Transparent
        };
    }

    private static Brush GetStatusForeground(object? value)
    {
        return value switch
        {
            WorkTaskStatus.New => StatusNewForeground,
            WorkTaskStatus.InProgress => StatusInProgressForeground,
            WorkTaskStatus.Completed => StatusCompletedForeground,
            WorkTaskStatus.Deferred => StatusDeferredForeground,
            WorkTaskStatus.Cancelled => StatusCancelledForeground,
            _ => CreateBrush("#16324F")
        };
    }

    private static Brush GetPriorityBackground(object? value)
    {
        return value switch
        {
            WorkTaskPriority.Low => PriorityLowBackground,
            WorkTaskPriority.Normal => PriorityNormalBackground,
            WorkTaskPriority.High => PriorityHighBackground,
            WorkTaskPriority.Urgent => PriorityUrgentBackground,
            _ => Brushes.Transparent
        };
    }

    private static Brush GetPriorityForeground(object? value)
    {
        return value switch
        {
            WorkTaskPriority.Low => PriorityLowForeground,
            WorkTaskPriority.Normal => PriorityNormalForeground,
            WorkTaskPriority.High => PriorityHighForeground,
            WorkTaskPriority.Urgent => PriorityUrgentForeground,
            _ => CreateBrush("#16324F")
        };
    }

    private static SolidColorBrush CreateBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFrom(hex)!;
        brush.Freeze();
        return brush;
    }
}
