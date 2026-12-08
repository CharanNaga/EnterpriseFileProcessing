using EFPRP.AdvancedCSharp.Services;

namespace EFPRP.AdvancedCSharp.Models
{
    public class TransactionProcessor
    {
        public event EventHandler<TransactionEventArgs>? TransactionProcessed;
        //Create an event named TransactionRejected. Raise it whenever a transaction has an invalid amount
        public event EventHandler<TransactionEventArgs>? TransactionRejected;
        public void ProcessTransaction(Transaction transaction)
        {
            ArgumentNullException.ThrowIfNull(transaction);

            if (transaction.Amount <= 0)
            {
                Console.WriteLine($"Rejected: {transaction.TransactionId} - Invalid amount.");
                OnTransactionRejected(
                    new TransactionEventArgs(
                        transaction.TransactionId,
                        transaction.VendorName,
                        transaction.Amount));
                return;
            }

            Console.WriteLine($"Processing: {transaction.TransactionId}");

            // Simulate successful transaction processing.
            Console.WriteLine($"Successfully processed: {transaction.TransactionId}");

            OnTransactionProcessed(
                new TransactionEventArgs(
                    transaction.TransactionId,
                    transaction.VendorName,
                    transaction.Amount));
        }

        protected virtual void OnTransactionProcessed(
            TransactionEventArgs e)
        {
            TransactionProcessed?.Invoke(this, e);
        }

        protected virtual void OnTransactionRejected(
            TransactionEventArgs e)
        {
            TransactionRejected?.Invoke(this, e);
        }
    }
}
