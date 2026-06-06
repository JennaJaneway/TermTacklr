namespace TermTacklr.Views;

public partial class TermPage : ContentPage
{
    public TermPage()
    {
        InitializeComponent();
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Saved", "Term information will be saved here.", "OK");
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
            await DisplayAlert("Deleted", "Term will be deleted here.", "OK");
        }
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}