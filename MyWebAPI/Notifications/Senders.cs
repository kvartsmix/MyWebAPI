using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public class ConsoleSender : INotificationSender
{
    public NotificationChannel Channel => NotificationChannel.Console;

    public Task<string> SendAsync(StorageTenant tenant, string message)
    {
        Console.WriteLine($"[Console] {tenant.FullName}: {message}");
        return Task.FromResult($"Виведено в консоль для {tenant.FullName}.");
    }
}

public class EmailSender : INotificationSender
{
    public NotificationChannel Channel => NotificationChannel.Email;

    public Task<string> SendAsync(StorageTenant tenant, string message)
    {
        Console.WriteLine($"[Email] To: {tenant.Email} | {message}");
        return Task.FromResult($"Email надіслано на {tenant.Email}.");
    }
}

public class SmsSender : INotificationSender
{
    public NotificationChannel Channel => NotificationChannel.Sms;

    public Task<string> SendAsync(StorageTenant tenant, string message)
    {
        Console.WriteLine($"[SMS] To: {tenant.PhoneNumber} | {message}");
        return Task.FromResult($"SMS надіслано на {tenant.PhoneNumber}.");
    }
}