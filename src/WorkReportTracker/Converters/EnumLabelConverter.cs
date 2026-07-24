using System.Globalization;
using System.Windows.Data;
using WorkReportTracker.Models;

namespace WorkReportTracker.Converters;

public class EnumLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            WorkTaskStatus.New => "Новая",
            WorkTaskStatus.InProgress => "В работе",
            WorkTaskStatus.Completed => "Выполнена",
            WorkTaskStatus.Deferred => "Отложена",
            WorkTaskStatus.Cancelled => "Отменена",
            WorkTaskPriority.Low => "Низкий",
            WorkTaskPriority.Normal => "Обычный",
            WorkTaskPriority.High => "Высокий",
            WorkTaskPriority.Urgent => "Срочный",
            _ => value?.ToString() ?? string.Empty
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
