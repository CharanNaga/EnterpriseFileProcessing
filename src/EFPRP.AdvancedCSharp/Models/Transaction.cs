namespace EFPRP.AdvancedCSharp.Models
{
    public class Transaction
    {
        public string TransactionId { get; set; }
        public string VendorName { get; set; }
        public decimal Amount { get; set; }

        public Transaction(string transactionId, string vendorName, decimal amount)
        {
            TransactionId = transactionId;
            VendorName = vendorName;
            Amount = amount;
        }
    }
}
