namespace EFPRP.TransactionProcessor.Models
{
    public class InternationalTransaction : Transaction
    {
        public InternationalTransaction(
            string transactionId,
            string vendorName,
            decimal amount)
            : base(transactionId, vendorName, amount)
        {
        }

        public override decimal CalculateProcessingFee()
        {
            // Implement the processing fee calculation logic for international transactions
            // For example, let's say the processing fee is 2.5% of the amount
            return Amount * 0.025m;
        }

        public override TransactionType GetTransactionType()
        {
            return TransactionType.International;
        }
    }
}
