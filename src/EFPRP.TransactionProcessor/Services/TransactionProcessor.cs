using EFPRP.TransactionProcessor.Models;
namespace EFPRP.TransactionProcessor.Services;

public class TransactionProcessor
{
    private readonly Dictionary<string, Transaction> encounteredTransactions = new();

    private readonly List<Transaction> validTransactions = new();

    private readonly List<Transaction> rejectedTransactions = new();

    private readonly List<Transaction> highValueTransactions = new();

    private readonly Dictionary<string, decimal> totalValidAmountsPerVendor = new();

    private readonly List<Transaction> allTransactions = new();

    private const decimal HighValueThreshold = 5000m;

    // Expose read-only views of the processing results
    public IReadOnlyList<Transaction> ValidTransactions => validTransactions;

    public IReadOnlyList<Transaction> RejectedTransactions => rejectedTransactions;

    public IReadOnlyList<Transaction> HighValueTransactions => highValueTransactions;

    public IReadOnlyList<Transaction> AllTransactions => allTransactions;

    public IReadOnlyDictionary<string, decimal> TotalValidAmountsPerVendor =>
        totalValidAmountsPerVendor;

    public decimal TotalAmount { get; private set; }

    public decimal AverageAmount { get; private set; }

    public Transaction? HighestValidTransaction { get; private set; }

    // Main processing method
    public void ProcessTransactions(List<Transaction> transactions)
    {

        foreach (Transaction transaction in transactions)
        {
            allTransactions.Add(transaction);
            Console.WriteLine();
            Console.WriteLine($"Processing: {transaction.TransactionId}");

            // Duplicate validation
            if (encounteredTransactions.ContainsKey(transaction.TransactionId))
            {
                Console.WriteLine("Rejected: Duplicate transaction ID.");

                rejectedTransactions.Add(transaction);

                continue;
            }

            encounteredTransactions.Add(
                transaction.TransactionId,
                transaction);

            // Amount validation
            if (!transaction.IsValidAmount())
            {
                Console.WriteLine("Rejected: Invalid transaction amount.");

                rejectedTransactions.Add(transaction);

                continue;
            }

            // Accept transaction
            validTransactions.Add(transaction);

            TotalAmount += transaction.Amount;
            //transaction.Amount = 0; //compile time error: Cannot assign to 'Amount' because set accessor is inaccessible

            Console.WriteLine("Accepted: Transaction processed.");

            // High-value transaction detection
            if (transaction.Amount >= HighValueThreshold)
            {
                highValueTransactions.Add(transaction);

                Console.WriteLine("Warning: High-value transaction detected.");
            }

            // Vendor-wise total calculation
            totalValidAmountsPerVendor.TryAdd(
                transaction.VendorName,
                0m);

            totalValidAmountsPerVendor[transaction.VendorName] +=
                transaction.Amount;
        }

        // Calculate average
        AverageAmount = validTransactions.Count > 0
            ? TotalAmount / validTransactions.Count
            : 0m;

        // Identify highest transaction
        HighestValidTransaction = validTransactions
            .OrderByDescending(t => t.Amount)
            .FirstOrDefault();
    }

    // Search transactions by ID
    public List<Transaction> SearchTransactions(string transactionId)
    {
        return AllTransactions
            .Where(t => t.TransactionId.Equals(
                transactionId,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Check whether a transaction was rejected
    public bool IsRejected(Transaction transaction)
    {
        return rejectedTransactions.Contains(transaction);
    }
}
