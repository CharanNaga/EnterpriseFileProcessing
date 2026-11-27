namespace EFPRP.TransactionProcessor.Models;

public abstract class Transaction
{
    public string TransactionId { get; private set; }

    public string VendorName { get; private set; }

    public decimal Amount { get; private set; }

    public static int MaxCount { get; } = 1000; //example for static & instance property

    // Parameterized constructor
    protected Transaction(
        string transactionId,
        string vendorName,
        decimal amount)
    {
        TransactionId = transactionId;
        VendorName = vendorName;
        Amount = amount;
    }

    // Business validation
    public bool IsValidAmount()
    {
        return Amount > 0;
    }

    public abstract decimal CalculateProcessingFee(); // Abstract method to be implemented by derived classes

    public abstract TransactionType GetTransactionType(); // Abstract method to be implemented by derived classes
}
