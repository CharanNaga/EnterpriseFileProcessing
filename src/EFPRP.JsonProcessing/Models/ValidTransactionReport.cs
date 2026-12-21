using System.Text.Json.Serialization;

namespace EFPRP.JsonProcessing.Models
{
    public class ValidTransactionsReport
    {
        [JsonPropertyName("summary")]
        public ProcessingSummary Summary { get; set; } = new();

        [JsonPropertyName("transactions")]
        public List<Transaction> Transactions { get; set; } = new();
    }
}