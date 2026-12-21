using System.Text.Json.Serialization;

namespace EFPRP.JsonProcessing.Models
{
    public class Transaction
    {
        [JsonPropertyName("transactionId")]
        public string? TransactionId { get; set; }

        [JsonPropertyName("vendorName")]
        public string? VendorName { get; set; }

        [JsonPropertyName("amount")]
        public decimal? Amount { get; set; }

        [JsonPropertyName("vendorDetails")]
        public VendorDetails? VendorDetails { get; set; }
    }
}