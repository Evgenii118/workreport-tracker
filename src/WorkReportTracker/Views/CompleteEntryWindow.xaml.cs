using System.Windows;
using WorkReportTracker.Models;

namespace WorkReportTracker.Views;

public partial class CompleteEntryWindow : Window
{
    public CompleteEntryWindow()
    {
        InitializeComponent();
    }

    public CompleteTimerInput? Result { get; private set; }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Result = new CompleteTimerInput
        {
            WorkDescription = WorkDescriptionTextBox.Text,
            Result = ResultTextBox.Text,
            MarkTaskAsCompleted = MarkCompletedCheckBox.IsChecked == true,
            IsBillable = BillableCheckBox.IsChecked == true
        };

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
