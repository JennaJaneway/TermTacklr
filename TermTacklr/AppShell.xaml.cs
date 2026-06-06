using TermTacklr.Views;

namespace TermTacklr;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("Term", typeof(TermPage));
    }
}
