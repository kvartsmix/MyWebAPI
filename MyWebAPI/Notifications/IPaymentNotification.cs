using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public enum PaymentNotificationType
{
    Active,
    Reminder,
    Overdue
}

public interface IPaymentNotification
{
    PaymentNotificationType Type { get; }
    string GetMessage(StorageLeaseContract contract);
}