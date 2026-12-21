namespace EFPRP.JsonProcessing.Models
{
    public class RejectedTransaction
    {
        public string? TransactionId { get; set; }
        public string? VendorName { get; set; }
        public decimal? Amount { get; set; }
        public string RejectionReason { get; set; } = string.Empty;
    }
}