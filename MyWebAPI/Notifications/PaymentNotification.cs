using MyWebAPI.Models;

namespace MyWebAPI.Notifications;

public class ActiveContractNotification : IPaymentNotification
{
    public PaymentNotificationType Type => PaymentNotificationType.Active;

    public string GetMessage(StorageLeaseContract contract)
    {
        int daysRemaining = (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
        return $"Договір активний. До наступного платежу залишилося днів: {daysRemaining}.";
    }
}

public class ReminderNotification : IPaymentNotification
{
    public PaymentNotificationType Type => PaymentNotificationType.Reminder;

    public string GetMessage(StorageLeaseContract contract)
    {
        int daysRemaining = (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
        return $"Нагадування про сплату. До наступного платежу залишилося днів: {daysRemaining}. " +
               "Будь ласка, сплатіть вчасно, інакше доступ до боксу буде заблоковано.";
    }
}

public class OverdueNotification : IPaymentNotification
{
    public PaymentNotificationType Type => PaymentNotificationType.Overdue;

    public string GetMessage(StorageLeaseContract contract)
    {
        int daysRemaining = (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
        return $"Оплата прострочена вже {-daysRemaining} днів.";
    }
}