using EFPRP.TransactionProcessor.Exceptions;
using EFPRP.TransactionProcessor.Interfaces;
using EFPRP.TransactionProcessor.Models;
using System.Runtime.Intrinsics.X86;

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

    //-----------------------LINQ Methods--------------------------

    // Retrieve valid transactions above a specified amount.
    public List<Transaction> GetTransactionsAboveAmount(decimal amount)
    {
        return ValidTransactions
            .Where(t => t.Amount > amount)
            .OrderByDescending(t => t.Amount)
            .ToList();
    }

    // Retrieve transactions belonging to a vendor.
    public List<Transaction> GetTransactionsByVendor(string vendorName)
    {
        return ValidTransactions
            .Where(t => string.Equals(
                t.VendorName,
                vendorName,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Retrieve the top N valid transactions.
    public List<Transaction> GetTopTransactions(int count)
    {
        return ValidTransactions
            .OrderByDescending(t => t.Amount)
            .Take(count)
            .ToList();
    }

    // Generate vendor-wise transaction summaries.
    public Dictionary<string, decimal> GetVendorWiseTransactionTotals()
    {
        return ValidTransactions
            .GroupBy(t => t.VendorName)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(t => t.Amount));
    }

    //Generate vendor-wise transaction counts.

    public Dictionary<string, int> GetVendorWiseTransactionCounts()
    {
        return ValidTransactions
            .GroupBy(t => t.VendorName)
            .ToDictionary(
                group => group.Key,
                group => group.Count());
    }

    // Retrieve the highest valid transaction.
    public Transaction? GetHighestValueTransaction()
    {
        return ValidTransactions
            .OrderByDescending(t => t.Amount)
            .FirstOrDefault();
    }

    // Use Select() to retrieve only TransactionId, VendorName, and Amount of valid transactions
    public IEnumerable<(string TransactionId,string VendorName,decimal Amount)> GetSelectedFields()
    {
        return ValidTransactions
            .Select(t => (t.TransactionId,
                 t.VendorName,
                 t.Amount));
    }

    //Display all valid transactions sorted by Amount in descending order using OrderByDescending()
    public List<Transaction> GetValidTransactionsSortedByAmount()
    {
        return ValidTransactions
            .OrderByDescending(t => t.Amount)
            .ToList();
    }

    //Use Any() to check whether any valid transaction exceeds supplied amount
    public bool AnyTransactionsExceedAmount(decimal amount)
    {
        return ValidTransactions.Any(t => t.Amount > amount);
    }

    //Use All() to check whether all valid transactions have positive amounts.
    public bool AllTransactionsHavePositiveAmounts()
    {
        return ValidTransactions.All(t => t.Amount > 0);
    }

    //Find duplicate transaction IDs using GroupBy() and Where()
    public List<string> FindDuplicateTransactionIds()
    {
        return AllTransactions
            .GroupBy(t => t.TransactionId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();
    }

    // Find the top N valid transactions for a specific vendor, sorted by amount in descending order.
    public List<Transaction> GetTopTransactionsByVendor(string vendorName, int count)
    {
        return ValidTransactions
        .Where(t => string.Equals(
            t.VendorName,
            vendorName,
            StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(t => t.Amount)
        .Take(count)
        .ToList();
    }

    //-----------------------LINQ Methods End--------------------------

    // Exceptional Handling: Process transactions with exception handling for unexpected errors
    // This method wraps the CalculateProcessingFee() call in a try-catch block
    public decimal CalculateTransactionFeeSafely(Transaction transaction)
    {
        try
        {
            return transaction.CalculateProcessingFee();
        }
        catch (Exception ex)
        {
            throw new TransactionProcessingException(
                transaction.TransactionId,
                "Unable to calculate processing fee.",
                ex);
        }
    }

    //Create a method that throws ArgumentException when a transaction amount is zero or negative. Include the parameter name
    public void ValidateTransactionAmount(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        if (transaction.Amount <= 0)
        {
            throw new ArgumentException(
                "Transaction amount must be greater than zero.",
                nameof(transaction));
        }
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
