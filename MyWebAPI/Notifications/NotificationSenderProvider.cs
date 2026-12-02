namespace MyWebAPI.Notifications;

public interface INotificationSenderProvider
{
    INotificationSender Get(NotificationChannel channel);
}

public class NotificationSenderProvider : INotificationSenderProvider
{
    private readonly IEnumerable<INotificationSender> _senders;

    public NotificationSenderProvider(IEnumerable<INotificationSender> senders) =>
        _senders = senders;

    public INotificationSender Get(NotificationChannel channel) =>
        _senders.FirstOrDefault(s => s.Channel == channel)
        ?? throw new InvalidOperationException($"Канал '{channel}' не зареєстровано.");
}