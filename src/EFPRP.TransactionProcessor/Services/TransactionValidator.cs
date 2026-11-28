using EFPRP.TransactionProcessor.Interfaces;
using EFPRP.TransactionProcessor.Models;

namespace EFPRP.TransactionProcessor.Services
{
    public class TransactionValidator : ITransactionValidator
    {
        public string? Validate(Transaction transaction)
        {
            if (!transaction.IsValidAmount())
            {
                return "Invalid transaction amount.";
            }

            return null;
        }
    }
}
