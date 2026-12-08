namespace EFPRP.AdvancedCSharp.Services
{
    public class NotificationService
    {
        public void SendNotification(object? sender, TransactionEventArgs e)
        {
            Console.WriteLine($"Notification: Transaction {e.TransactionId} for vendor {e.VendorName} with amount {e.Amount} has been processed.");
        }

        public void WriteAuditLog(object? sender, TransactionEventArgs e)
        {
            Console.WriteLine($"Audit Log: Transaction {e.TransactionId} for vendor {e.VendorName} with amount {e.Amount} has been logged.");
        }

        public void SendRejectionNotification(object? sender, TransactionEventArgs e)
        {
            Console.WriteLine($"Notification: Transaction {e.TransactionId} for vendor {e.VendorName} with amount {e.Amount} has been rejected due to invalid amount.");
        }

        public void WriteRejectionAuditLog(object? sender, TransactionEventArgs e)
        {
            Console.WriteLine($"Audit Log: Transaction {e.TransactionId} for vendor {e.VendorName} with amount {e.Amount} has been logged as rejected.");
        }
    }
}
