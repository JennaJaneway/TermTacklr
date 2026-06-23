using Microsoft.Extensions.Logging;
using TermTacklr.Data;
using TermTacklr.Views;
using Plugin.LocalNotification;

namespace TermTacklr
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "termtacklr.db3");

            builder.Services.AddSingleton(new DatabaseService(dbPath));

            builder.Services.AddTransient<TermPage>();

            builder.Services.AddSingleton<Dashboard>();

            builder.Services.AddTransient<CoursePage>();

            builder.Services.AddTransient<AssessmentPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
