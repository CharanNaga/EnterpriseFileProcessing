using EFPRP.VendorApi.Models;

namespace EFPRP.VendorApi.Services;

public class TransactionService : ITransactionService
{
    private static readonly List<Transaction> transactions = new()
    {
        new Transaction
        {
            TransactionId = "TXN5001",
            VendorName = "ABC",
            Amount = 5000,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        },
        new Transaction
        {
            TransactionId = "TXN5002",
            VendorName = "XYZ",
            Amount = 7500,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        }
    };

    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
        ILogger<TransactionService> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<Transaction> GetAllTransactions()
    {
        _logger.LogInformation("Retrieving all transactions.");
        return transactions.ToList();
    }

    public Transaction? GetTransactionById(string transactionId)
    {
        _logger.LogInformation("Retrieving transaction with ID {TransactionId}", transactionId);
        return transactions.FirstOrDefault(
            t => string.Equals(
                t.TransactionId,
                transactionId,
                StringComparison.OrdinalIgnoreCase));
    }

    public Transaction? CreateTransaction(
        CreateTransactionRequest request)
    {
        _logger.LogInformation("Checking if transaction with ID {TransactionId} already exists.", request.TransactionId);
        bool transactionExists = transactions.Any(
            t => string.Equals(
                t.TransactionId,
                request.TransactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transactionExists)
        {
             _logger.LogWarning("Duplicate transaction detected: {TransactionId}", request.TransactionId);
            return null;
        }

        _logger.LogInformation("Creating transaction with ID {TransactionId}",request.TransactionId);

        Transaction transaction = new()
        {
            TransactionId = request.TransactionId,
            VendorName = request.VendorName,
            Amount = request.Amount,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        };

        transactions.Add(transaction);
        _logger.LogInformation("Transaction created with ID {TransactionId}", transaction.TransactionId);
        return transaction;
    }

    public Transaction? UpdateTransaction(
        string transactionId,
        UpdateTransactionRequest request)
    {
        Transaction? transaction =
            GetTransactionById(transactionId);

        if (transaction is null)
        {
            _logger.LogWarning("Transaction with ID {TransactionId} not found to update", transactionId);
            return null;
        }

        _logger.LogInformation("Updating transaction with ID {TransactionId}", transactionId);

        transaction.VendorName = request.VendorName;
        transaction.Amount = request.Amount;

        _logger.LogInformation("Transaction with ID {TransactionId} updated successfully.", transactionId);

        return transaction;
    }

    public Transaction? UpdateTransactionAmount(
        string transactionId,
        UpdateTransactionAmountRequest request)
    {
        Transaction? transaction =
            GetTransactionById(transactionId);

        if (transaction is null)
        {
            _logger.LogWarning("Transaction with ID {TransactionId} not found to update amount", transactionId);
            return null;
        }
        _logger.LogInformation("Updating transaction amount for ID {TransactionId}", transactionId);

        transaction.Amount = request.Amount;

        return transaction;
    }

    public bool DeleteTransaction(string transactionId)
    {
        Transaction? transaction =
            GetTransactionById(transactionId);

        if (transaction is null)
        {
            _logger.LogWarning("Transaction with ID {TransactionId} not found to delete", transactionId);
            return false;
        }

        transactions.Remove(transaction);
        _logger.LogInformation("Transaction {TransactionId} deleted successfully.",transactionId);

        return true;
    }

    public Transaction? GetHighestValueTransaction()
    {
        Transaction? transaction = transactions
            .OrderByDescending(t => t.Amount)
            .FirstOrDefault();

        if(transaction is null)
        {
            _logger.LogWarning("No transactions found to retrieve the highest value transaction.");
            return null;
        }
        _logger.LogInformation("Highest value transaction found: ID={TransactionId}", transaction.TransactionId);
        return transaction;
    }

    public IReadOnlyDictionary<string, decimal> GetVendorWiseTotals()
    {
        _logger.LogInformation("Calculating vendor-wise totals.");
        return transactions
                .GroupBy(
                    t => t.VendorName,
                    StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(t => t.Amount),
                    StringComparer.OrdinalIgnoreCase);
    }
}