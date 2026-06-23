using Plugin.LocalNotification;

namespace TermTacklr.Services;

public static class NotificationService
{
    public static async Task RequestPermission()
    {
        await LocalNotificationCenter.Current.RequestNotificationPermission();
    }

    public static void ScheduleCourseNotification(int id, string title, string description, DateTime notifyTime)
    {
        var request = new NotificationRequest
        {
            NotificationId = id,
            Title = title,
            Description = description
        };

        if (notifyTime > DateTime.Now)
        {
            request.Schedule = new NotificationRequestSchedule
            {
                NotifyTime = notifyTime
            };
        }

        LocalNotificationCenter.Current.Show(request);
    }

    public static void ScheduleTestNotification()
    {
        ScheduleCourseNotification(
            999,
            "TermTacklr Test",
            "Notifications are working!",
            DateTime.Now.AddSeconds(10));
    }
}