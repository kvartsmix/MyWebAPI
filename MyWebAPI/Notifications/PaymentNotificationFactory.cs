using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public interface IPaymentNotificationFactory
{
    PaymentNotification Create(StorageLeaseContract contract, INotificationSender sender);
}

public class PaymentNotificationFactory : IPaymentNotificationFactory
{
    public PaymentNotification Create(StorageLeaseContract contract, INotificationSender sender)
    {
        if (!contract.IsInvoice())
            return new ActiveContractNotification(sender);

        int daysRemaining = (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
        return daysRemaining < 0
            ? new OverdueNotification(sender)
            : new ReminderNotification(sender);
    }
}