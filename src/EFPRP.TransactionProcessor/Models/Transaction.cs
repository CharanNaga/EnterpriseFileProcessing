namespace EFPRP.TransactionProcessor.Models;

public class Transaction
{
    public string TransactionId { get; private set; }

    public string VendorName { get; private set; }

    public decimal Amount { get; private set; }

    public static int MaxCount { get; } = 1000; //example for static & instance property

    // Parameterized constructor
    public Transaction(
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
}
