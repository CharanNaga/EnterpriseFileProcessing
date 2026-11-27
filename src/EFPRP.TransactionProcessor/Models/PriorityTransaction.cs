namespace EFPRP.TransactionProcessor.Models
{
    public class PriorityTransaction : Transaction
    {
        public PriorityTransaction(
            string transactionId,
            string vendorName,
            decimal amount)
            : base(transactionId, vendorName, amount)
        {
        }
        public override decimal CalculateProcessingFee()
        {
            // Example: Processing fee is 3% of the amount for priority transactions
            return Amount * 0.03m;
        }

        public override TransactionType GetTransactionType()
        {
            return TransactionType.Priority;
        }
    }
}
