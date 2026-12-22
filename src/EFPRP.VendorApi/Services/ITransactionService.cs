using EFPRP.VendorApi.Models;

namespace EFPRP.VendorApi.Services
{
    public interface ITransactionService
    {
        IReadOnlyList<Transaction> GetAllTransactions();
        Transaction? GetTransactionById(string transactionId);
        Transaction? CreateTransaction(CreateTransactionRequest request);
        Transaction? UpdateTransaction(string transactionId, UpdateTransactionRequest request);
        Transaction? UpdateTransactionAmount(string transactionId, UpdateTransactionAmountRequest request);
        bool DeleteTransaction(string transactionId);
        Transaction? GetHighestValueTransaction();
        IReadOnlyDictionary<string, decimal> GetVendorWiseTotals();
    }
}