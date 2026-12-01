using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public interface IPaymentNotificationFactory
{
    IPaymentNotification Create(StorageLeaseContract contract);
}

public class PaymentNotificationFactory : IPaymentNotificationFactory
{
    private readonly IEnumerable<IPaymentNotification> _notifications;

    public PaymentNotificationFactory(IEnumerable<IPaymentNotification> notifications)
    {
        _notifications = notifications;
    }

    public IPaymentNotification Create(StorageLeaseContract contract)
    {
        var type = DetermineType(contract);

        return _notifications.FirstOrDefault(n => n.Type == type)
            ?? throw new InvalidOperationException($"Сповіщення типу '{type}' не зареєстроване.");
    }

    private static PaymentNotificationType DetermineType(StorageLeaseContract contract)
    {
        if (!contract.IsInvoice())
            return PaymentNotificationType.Active;

        int daysRemaining = (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
        return daysRemaining < 0
            ? PaymentNotificationType.Overdue
            : PaymentNotificationType.Reminder;
    }
}