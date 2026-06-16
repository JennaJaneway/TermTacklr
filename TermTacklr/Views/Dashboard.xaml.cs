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

        DashboardStackLayout.Clear();

        var terms = await _databaseService.GetTermsAsync();

        foreach (var term in terms)
        {
            var termLayout = new HorizontalStackLayout
            {
                Spacing = 10
            };

            termLayout.Add(new Label
            {
                Text = term.TermTitle,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold
            });

            termLayout.Add(new Label
            {
                Text = $"({term.StartDate:MM/dd/yyyy} - {term.EndDate:MM/dd/yyyy})",
                FontSize = 12,
                TextColor = Colors.Gray,
                VerticalOptions = LayoutOptions.Center
            });

            DashboardStackLayout.Add(termLayout);


            var courses = await _databaseService.GetCoursesByTermAsync(term.Id);

            foreach (var course in courses)
            {
                var courseLabel = new Label
                {
                    Text = $"{course.CourseTitle} - {course.Status}",
                    FontSize = 16
                };

                var courseBorder = new Border
                {
                    Margin = new Thickness(20, 2, 0, 2),
                    Padding = new Thickness(8),
                    Content = courseLabel
                };

                switch (course.Status)
                {
                    case "Active":
                        courseBorder.BackgroundColor = Colors.LightGreen;
                        break;

                    case "Completed":
                        courseBorder.BackgroundColor = Colors.LightBlue;
                        break;

                    case "Dropped":
                        courseBorder.BackgroundColor = Colors.LightGray;
                        courseLabel.FontAttributes = FontAttributes.Italic;
                        courseLabel.TextColor = Colors.DarkGray;
                        break;

                    default: // Planned
                        courseBorder.BackgroundColor = Colors.LightGray;
                        break;
                }

                var tapGesture = new TapGestureRecognizer();

                tapGesture.Tapped += async (s, e) =>
                {
                    await Shell.Current.GoToAsync($"{nameof(CoursePage)}?courseId={course.Id}");
                };

                courseBorder.GestureRecognizers.Add(tapGesture);

                DashboardStackLayout.Add(courseBorder);
            }
        }
    }

    private async void AddButton_Clicked(object sender, EventArgs e)
    {
        string action = await DisplayActionSheet(
            "Add New",
            "Cancel",
            null,
            "Add Term",
            "Add Course",
            "Add Assessment");

        if (action == "Add Term")
        {
            await Shell.Current.GoToAsync(nameof(TermPage));
        }
        else if (action == "Add Course")
        {
            await Shell.Current.GoToAsync(nameof(CoursePage));
        }
        else if (action == "Add Assessment")
        {
            await Shell.Current.GoToAsync(nameof(AssessmentPage));
        }
    }
}
