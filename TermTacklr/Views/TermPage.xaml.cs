using TermTacklr.Data;
using TermTacklr.Models;

namespace TermTacklr.Views;

public partial class TermPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public TermPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TermTitleEntry.Text))
        {
            await DisplayAlert("Missing Information", "Please enter a term title.", "OK");
            return;
        }

        if (EndDatePicker.Date < StartDatePicker.Date)
        {
            await DisplayAlert(
                "Invalid Dates",
                "The end date cannot be before the start date.",
                "OK");

            return;
        }

        Term term = new Term
        {
            TermTitle = TermTitleEntry.Text,
            StartDate = StartDatePicker.Date,
            EndDate = EndDatePicker.Date
        };

        await _databaseService.SaveTermAsync(term);

        await DisplayAlert("Saved", "Term saved successfully.", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Confirm Delete",
            "Are you sure you want to delete this term?",
            "Yes",
            "No");

        if (confirm)
        {
            await DisplayAlert("Delete", "Delete functionality will be added later.", "OK");
        }
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

}