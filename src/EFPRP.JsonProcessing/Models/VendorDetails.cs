using System.Text.Json.Serialization;

namespace EFPRP.JsonProcessing.Models
{
    public class VendorDetails
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }
}