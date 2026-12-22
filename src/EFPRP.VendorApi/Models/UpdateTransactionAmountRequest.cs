using System.ComponentModel.DataAnnotations;

namespace EFPRP.VendorApi.Models
{
    public class UpdateTransactionAmountRequest
    {
        [Range(typeof(decimal),
        "0.01",
        "999999999999",
        ErrorMessage = "Amount must be greater than zero.")
            ]
        public decimal Amount { get; set; }
    }
}