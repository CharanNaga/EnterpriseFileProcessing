using EFPRP.TransactionProcessor.Interfaces;
using EFPRP.TransactionProcessor.Models;

namespace EFPRP.TransactionProcessor.Services;

public class TransactionProcessor
{
    // Dependency injection of the transaction validator
    private readonly ITransactionValidator transactionValidator;

    private const decimal HighValueThreshold = 5000m;
    private readonly Dictionary<string, Transaction> encounteredTransactions = new();

    private readonly List<Transaction> validTransactions = new();

    private readonly List<Transaction> rejectedTransactions = new();

    private readonly List<Transaction> highValueTransactions = new();

    private readonly Dictionary<string, decimal> totalValidAmountsPerVendor = new();

    private readonly Dictionary<string, decimal> totalProcessingFeesPerVendor = new();

    private readonly List<Transaction> allTransactions = new();

    // Transaction type-wise totals
    private readonly Dictionary<TransactionType, decimal> totalAmountsByType = new();

    private readonly Dictionary<TransactionType, decimal> totalProcessingFeesByType = new();


    // Expose read-only views of the processing results
    public IReadOnlyList<Transaction> ValidTransactions => validTransactions;

    public IReadOnlyList<Transaction> RejectedTransactions => rejectedTransactions;

    public IReadOnlyList<Transaction> HighValueTransactions => highValueTransactions;

    public IReadOnlyList<Transaction> AllTransactions => allTransactions;

    public IReadOnlyDictionary<string, decimal> TotalValidAmountsPerVendor =>
        totalValidAmountsPerVendor;

    public IReadOnlyDictionary<string, decimal> TotalProcessingFeesPerVendor =>
        totalProcessingFeesPerVendor;

    public IReadOnlyDictionary<TransactionType, decimal> TotalAmountsByType =>
        totalAmountsByType;

    public IReadOnlyDictionary<TransactionType, decimal> TotalProcessingFeesByType =>
        totalProcessingFeesByType;

    public decimal TotalAmount { get; private set; }

    public decimal AverageAmount { get; private set; }

    public Transaction? HighestValidTransaction { get; private set; }

    // Constructor with dependency injection
    public TransactionProcessor(ITransactionValidator transactionValidator)
    {
        this.transactionValidator = transactionValidator;
    }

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

            //Amount validation using the injected validator
            string? validationError = transactionValidator.Validate(transaction);

            if (validationError is not null)
            {
                Console.WriteLine($"Rejected: {validationError}");
                rejectedTransactions.Add(transaction);
                continue;
            }


            // Accept transaction
            validTransactions.Add(transaction);

            TotalAmount += transaction.Amount;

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

            // Vendor-wise processing fee calculation
            totalProcessingFeesPerVendor.TryAdd(
                transaction.VendorName,
                0m);

            totalProcessingFeesPerVendor[transaction.VendorName] +=
                transaction.CalculateProcessingFee();
        }

        // Calculate average
        AverageAmount = validTransactions.Count > 0
            ? TotalAmount / validTransactions.Count
            : 0m;

        // Identify highest transaction
        HighestValidTransaction = validTransactions
            .OrderByDescending(t => t.Amount)
            .FirstOrDefault();

        // Calculate transaction type-wise totals
        CalculateTransactionTypeWiseTotals();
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

    // Calculate total processing fees for valid transactions
    public decimal CalculateTotalProcessingFees()
    {
        return validTransactions.Sum(
            transaction => transaction.CalculateProcessingFee());
    }

    // Calculate transaction type-wise amounts and processing fees
    private void CalculateTransactionTypeWiseTotals()
    {
        totalAmountsByType.Clear();
        totalProcessingFeesByType.Clear();

        foreach (Transaction transaction in validTransactions)
        {
            TransactionType transactionType = transaction.GetTransactionType();

            totalAmountsByType.TryAdd(transactionType, 0m);
            totalProcessingFeesByType.TryAdd(transactionType, 0m);

            totalAmountsByType[transactionType] += transaction.Amount;

            totalProcessingFeesByType[transactionType] +=
                transaction.CalculateProcessingFee();
        }
    }
}
