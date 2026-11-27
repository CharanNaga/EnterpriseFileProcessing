namespace EFPRP.TransactionProcessor.Models
{
    public class DomesticTransaction : Transaction
    {
        public DomesticTransaction(
            string transactionId,
            string vendorName,
            decimal amount)
            : base(transactionId, vendorName, amount)
        {
        }

        public override decimal CalculateProcessingFee()
        {
            // Implement the processing fee calculation logic for domestic transactions
            // For example, let's say the processing fee is 1% of the amount
            return Amount * 0.01m;
        }

        public override TransactionType GetTransactionType()
        {
            return TransactionType.Domestic;
        }
    }
}
