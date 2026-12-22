using System.ComponentModel.DataAnnotations;

namespace EFPRP.VendorApi.Models
{
    public class CreateTransactionRequest
    {
        [Required]
        public string TransactionId { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string VendorName { get; set; } = string.Empty;

        [Range(typeof(decimal),
        "0.01",
        "999999999999",
        ErrorMessage = "Amount must be greater than zero.")
            ]
        public decimal Amount { get; set; }

    }
}
