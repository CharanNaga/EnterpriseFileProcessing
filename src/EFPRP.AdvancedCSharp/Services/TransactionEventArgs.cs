namespace EFPRP.AdvancedCSharp.Services
{
    public class TransactionEventArgs : EventArgs
    {
        public string TransactionId { get; }
        public string VendorName { get; }
        public decimal Amount { get; }

        public TransactionEventArgs(string transactionId, string vendorName, decimal amount)
        {
            TransactionId = transactionId;
            VendorName = vendorName;
            Amount = amount;
        }
    }
}
