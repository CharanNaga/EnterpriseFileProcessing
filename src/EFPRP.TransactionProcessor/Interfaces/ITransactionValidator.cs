using EFPRP.TransactionProcessor.Models;

namespace EFPRP.TransactionProcessor.Interfaces
{
    public interface ITransactionValidator
    {
        string? Validate(Transaction transaction);   
    }
}
