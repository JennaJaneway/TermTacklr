using TermTacklr.Views;

namespace TermTacklr;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(TermPage), typeof(TermPage));
        Routing.RegisterRoute(nameof(CoursePage), typeof(CoursePage));
        Routing.RegisterRoute(nameof(AssessmentPage), typeof(AssessmentPage));
    }
}
