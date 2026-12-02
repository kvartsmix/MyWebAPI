using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public enum NotificationChannel
{
    Console,
    Email,
    Sms
}

public interface INotificationSender
{
    NotificationChannel Channel { get; }
    Task<string> SendAsync(StorageTenant tenant, string message);
}