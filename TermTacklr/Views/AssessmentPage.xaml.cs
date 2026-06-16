namespace TermTacklr.Views;

public partial class AssessmentPage : ContentPage
{
    public AssessmentPage()
    {
        InitializeComponent();
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Save", "Assessment save functionality will be added later.", "OK");
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Delete", "Assessment delete functionality will be added later.", "OK");
    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}