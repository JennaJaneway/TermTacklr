using TermTacklr.Data;
using TermTacklr.Views;

namespace TermTacklr.Views;

public partial class Dashboard : ContentPage
{
    private readonly DatabaseService _databaseService;

    public Dashboard(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        TermsCollectionView.ItemsSource = await _databaseService.GetTermsAsync();
    }

    private async void AddTermButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(TermPage));
    }
}
