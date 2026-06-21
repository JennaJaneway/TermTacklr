using TermTacklr.Data;
using TermTacklr.Models;

namespace TermTacklr.Views;

[QueryProperty(nameof(TermId), "termId")]
public partial class TermPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private int _termId;

    public string TermId
    {
        set
        {
            _termId = int.Parse(value);
        }
    }

    public TermPage(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_termId != 0)
        {
            await LoadTerm();
        }
    }

    private async Task LoadTerm()
    {
        var term = await _databaseService.GetTermAsync(_termId);

        if (term == null)
            return;

        TermTitleEntry.Text = term.TermTitle;
        StartDatePicker.Date = term.StartDate;
        EndDatePicker.Date = term.EndDate;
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
            await DisplayAlert("Invalid Dates", "The end date cannot be before the start date.", "OK");
            return;
        }

        Term term = new Term
        {
            Id = _termId,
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
            "Delete Term",
            "Are you sure you want to delete this term?",
            "Yes",
            "No");

        if (!confirm)
            return;

        var term = await _databaseService.GetTermAsync(_termId);

        if (term != null)
        {
            await _databaseService.DeleteTermAsync(term);
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}