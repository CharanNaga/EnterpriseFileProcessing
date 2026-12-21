using System.Text.Json.Serialization;

namespace EFPRP.JsonProcessing.Models
{
    public class ProcessingSummary
    {
        [JsonPropertyName("totalValidTransactions")]
        public int TotalValidTransactions { get; set; }

        [JsonPropertyName("totalRejectedTransactions")]
        public int TotalRejectedTransactions { get; set; }

        [JsonPropertyName("totalValidTransactionAmount")]
        public decimal TotalValidTransactionAmount { get; set; }

        [JsonPropertyName("vendorWiseTotals")]
        public List<VendorTransactionTotal> VendorWiseTotals { get; set; } = new();
    }

    public class VendorTransactionTotal
    {
        [JsonPropertyName("vendorName")]
        public string? VendorName { get; set; }

        [JsonPropertyName("transactionCount")]
        public int TransactionCount { get; set; }

        [JsonPropertyName("totalTransactionAmount")]
        public decimal TotalTransactionAmount { get; set; }
    }
}
