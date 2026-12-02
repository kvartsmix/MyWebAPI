using MyWebAPI.Models;
namespace MyWebAPI.Notifications;

public enum PaymentNotificationType
{
    Active,
    Reminder,
    Overdue
}

public abstract class PaymentNotification
{
    protected INotificationSender Sender { get; }

    protected PaymentNotification(INotificationSender sender) => Sender = sender;

    public abstract string BuildMessage(StorageLeaseContract contract);

    public Task<string> NotifyAsync(StorageLeaseContract contract, StorageTenant tenant) =>
        Sender.SendAsync(tenant, BuildMessage(contract));

    protected static int DaysRemaining(StorageLeaseContract contract) =>
        (contract.NextPaymentDueDate - DateTime.UtcNow).Days;
}

public class ActiveContractNotification : PaymentNotification
{
    public ActiveContractNotification(INotificationSender sender) : base(sender) { }

    public override string BuildMessage(StorageLeaseContract contract) =>
        $"Договір активний. До наступного платежу залишилося днів: {DaysRemaining(contract)}.";
}

public class ReminderNotification : PaymentNotification
{
    public ReminderNotification(INotificationSender sender) : base(sender) { }

    public override string BuildMessage(StorageLeaseContract contract) =>
        $"Нагадування про сплату. До наступного платежу залишилося днів: {DaysRemaining(contract)}. " +
        "Будь ласка, сплатіть вчасно, інакше доступ до боксу буде заблоковано.";
}

public class OverdueNotification : PaymentNotification
{
    public OverdueNotification(INotificationSender sender) : base(sender) { }

    public override string BuildMessage(StorageLeaseContract contract) =>
        $"Оплата прострочена вже {-DaysRemaining(contract)} днів.";
}