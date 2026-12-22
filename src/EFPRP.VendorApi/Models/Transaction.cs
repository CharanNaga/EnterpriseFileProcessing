namespace EFPRP.VendorApi.Models
{
    public class Transaction
    {
        public string TransactionId { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Accepted";
        public DateTime CreatedAtUtc { get; set; }
    }
}