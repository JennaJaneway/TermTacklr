using TermTacklr.Data;
using TermTacklr.Views;
using TermTacklr.Services;

namespace TermTacklr.Views;

public partial class Dashboard : ContentPage
{
    private readonly DatabaseService _databaseService;

    public Dashboard(DatabaseService databaseService)
    {
        InitializeComponent();
        _databaseService = databaseService;

        _ = NotificationService.RequestPermission();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        DashboardStackLayout.Clear();

        var terms = await _databaseService.GetTermsAsync();

        foreach (var term in terms)
        {
            var termLayout = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Padding = new Thickness(0, 4)
            };

            var termTextLayout = new HorizontalStackLayout
            {
                Spacing = 10
            };

            termTextLayout.Add(new Label
            {
                Text = term.TermTitle,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold
            });

            termTextLayout.Add(new Label
            {
                Text = $"({term.StartDate:MM/dd/yyyy} - {term.EndDate:MM/dd/yyyy})",
                FontSize = 12,
                TextColor = Colors.Gray,
                VerticalOptions = LayoutOptions.Center
            });

            var termChevron = new Label
            {
                Text = "›",
                FontSize = 24,
                TextColor = Colors.Gray,
                VerticalOptions = LayoutOptions.Center
            };

            termLayout.Add(termTextLayout, 0, 0);
            termLayout.Add(termChevron, 1, 0);

            var termTapGesture = new TapGestureRecognizer();

            termTapGesture.Tapped += async (s, e) =>
            {
                await Shell.Current.GoToAsync($"{nameof(TermPage)}?termId={term.Id}");
            };

            termLayout.GestureRecognizers.Add(termTapGesture);

            DashboardStackLayout.Add(termLayout);

            var courses = (await _databaseService.GetCoursesByTermAsync(term.Id))
                .OrderBy(c => c.Status == "Active" ? 0 :
                              c.Status == "Planned" ? 1 :
                              c.Status == "Completed" ? 2 :
                              c.Status == "Dropped" ? 3 : 4)
                .ThenBy(c => c.CourseTitle)
                .ToList();

            foreach (var course in courses)
            {
                var courseGrid = new Grid
                {
                    ColumnDefinitions =
    {
        new ColumnDefinition { Width = GridLength.Star },
        new ColumnDefinition { Width = GridLength.Auto }
    }
                };

                var courseLabel = new Label
                {
                    Text = $"{course.CourseTitle} - {course.Status}",
                    FontSize = 16,
                    VerticalOptions = LayoutOptions.Center
                };

                var courseChevron = new Label
                {
                    Text = "›",
                    FontSize = 24,
                    TextColor = Colors.Gray,
                    VerticalOptions = LayoutOptions.Center
                };

                courseGrid.Add(courseLabel, 0, 0);
                courseGrid.Add(courseChevron, 1, 0);

                var courseBorder = new Border
                {
                    Margin = new Thickness(20, 2, 0, 2),
                    Padding = new Thickness(8),
                    Content = courseGrid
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

                var assessments = await _databaseService.GetAssessmentsByCourseAsync(course.Id);

                foreach (var assessment in assessments)
                {
                    var assessmentGrid = new Grid
                    {
                        ColumnDefinitions =
                        {
                            new ColumnDefinition { Width = GridLength.Star },
                            new ColumnDefinition { Width = GridLength.Auto }
                        }
                    };

                    var assessmentLabel = new Label
                    {
                        Text = $"     • {assessment.AssessmentName} - {assessment.AssessmentType}",
                        FontSize = 14,
                        TextColor = course.Status == "Dropped" ? Colors.DarkGray : Colors.DarkSlateGray,
                        FontAttributes = course.Status == "Dropped" ? FontAttributes.Italic : FontAttributes.None,
                        VerticalOptions = LayoutOptions.Center
                    };

                    var assessmentChevron = new Label
                    {
                        Text = "›",
                        FontSize = 22,
                        TextColor = Colors.Gray,
                        VerticalOptions = LayoutOptions.Center
                    };

                    assessmentGrid.Add(assessmentLabel, 0, 0);
                    assessmentGrid.Add(assessmentChevron, 1, 0);

                    var assessmentBorder = new Border
                    {
                        Margin = new Thickness(40, 2, 0, 2),
                        Padding = new Thickness(8),
                        BackgroundColor = course.Status == "Dropped" ? Colors.LightGray : Colors.WhiteSmoke,
                        Content = assessmentGrid
                    };

                    var assessmentTapGesture = new TapGestureRecognizer();

                    assessmentTapGesture.Tapped += async (s, e) =>
                    {
                        await Shell.Current.GoToAsync($"{nameof(AssessmentPage)}?assessmentId={assessment.Id}");
                    };

                    assessmentBorder.GestureRecognizers.Add(assessmentTapGesture);

                    DashboardStackLayout.Add(assessmentBorder);
                }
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
