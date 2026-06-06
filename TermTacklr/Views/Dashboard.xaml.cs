namespace TermTacklr.Views;

public partial class Dashboard : ContentPage
{
    public Dashboard()
    {
        InitializeComponent();
    }

    private async void AddTermButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("Term");
    }
}
