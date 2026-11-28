using EFPRP.TransactionProcessor.Interfaces;
using EFPRP.TransactionProcessor.Models;

namespace EFPRP.TransactionProcessor.Services
{
    //provides own implementation of the ITransactionValidator interface to validate both the transaction amount and vendor name.
    public class AdvancedTransactionValidator : ITransactionValidator
    {
        public string? Validate(Transaction transaction)
        {
            // Validate transaction amount
            if (!transaction.IsValidAmount())
            {
                return "Invalid transaction amount.";
            }
            // Validate vendor name
            if (string.IsNullOrWhiteSpace(transaction.VendorName))
            {
                return "Vendor name cannot be empty.";
            }
            // Additional advanced validation logic can be added here
            return null; // Return null if valid
        }
    }
}
