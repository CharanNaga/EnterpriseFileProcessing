using EFPRP.TransactionProcessor.Interfaces;
using EFPRP.TransactionProcessor.Models;
using EFPRP.TransactionProcessor.Services;

class Program
{
    static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine(" ENTERPRISE FILE PROCESSING PLATFORM");
        Console.WriteLine(" TRANSACTION PROCESSING ENGINE");
        Console.WriteLine("==========================================");

        // Create Vendor objects
        Vendor vendor1 = new(
            "V001",
            "ABC",
            "India",
            "abc@example.com",
            true);

        Vendor vendor2 = new(
            "V002",
            "XYZ",
            "USA",
            "xyz@example.com",
            true);

        Vendor vendor3 = new(
            "V003",
            "PQR",
            "UK",
            "pqr@example.com",
            true);

        Console.WriteLine();
        Console.WriteLine("========== VENDOR DETAILS ==========");

        vendor1.DisplayVendorDetails();

        Console.WriteLine();

        vendor2.DisplayVendorDetails();

        Console.WriteLine();
        vendor3.DeactivateVendor();
        vendor3.DisplayVendorDetails();

        Console.WriteLine();
        vendor3.ActivateVendor();
        vendor3.DisplayVendorDetails();

        // Create transaction collection
        List<Transaction> transactions =
        [
            new DomesticTransaction("TXN1001", "ABC", 1000m),
            new DomesticTransaction("TXN1002", "ABC", 2500m),
            new InternationalTransaction("TXN1003", "XYZ", 5000m),
            new DomesticTransaction("TXN1004", "ABC", -500m),
            new InternationalTransaction("TXN1005", "XYZ", 10000m),
            new DomesticTransaction("TXN1002", "ABC", 2500m),
            new DomesticTransaction("TXN1006", "PQR", 750m),
            new DomesticTransaction("TXN1007", "LMN", 3000m),
            new InternationalTransaction("TXN1008", "LMN", 4000m),
            new InternationalTransaction("TXN1003", "XYZ", 2000m),
            new DomesticTransaction("TXN1010", "PQR", -200m),
            new InternationalTransaction("TXN1011", "ABC", 6500m),
            new PriorityTransaction("TXN1012", "XYZ", 1500m),
            new PriorityTransaction("TXN1013", "PQR", 800m),
            new PriorityTransaction("TXN1014", "LMN", 12000m)
        ]; //Polymorphic collection of transactions

        // Transaction trans = new Transaction("TXN1015", "ABC", 1000m); //COMPILE ERROR: Cannot create an instance of the abstract class 'Transaction'

        // Display transaction count limit
        Console.WriteLine($"Transactions Count Limit: {Transaction.MaxCount}");

        // Create TransactionProcessor object
        //TransactionProcessor processor = new TransactionProcessor(); //compile error: there is no argument that matches the required parameter 'transactionValidator' of 'TransactionProcessor.TransactionProcessor(ITransactionValidator)'

        //ITransactionValidator validator = new TransactionValidator();
        //TransactionProcessor processor = new TransactionProcessor(validator);


        ITransactionValidator advancedTransactionValidator = new AdvancedTransactionValidator();
        TransactionProcessor processor = new TransactionProcessor(advancedTransactionValidator);

        // Process transactions
        processor.ProcessTransactions(transactions);

        // Display processing summary
        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("          PROCESSING SUMMARY");
        Console.WriteLine("==========================================");

        Console.WriteLine($"Total Records Received: {transactions.Count}");

        Console.WriteLine($"Valid Transactions: {processor.ValidTransactions.Count}");

        Console.WriteLine($"Rejected Transactions: {processor.RejectedTransactions.Count}");

        Console.WriteLine($"High-Value Transactions: {processor.HighValueTransactions.Count}");

        Console.WriteLine($"Total Valid Transaction Amount: {processor.TotalAmount:N2}");

        Console.WriteLine($"Average Transaction Amount: {processor.AverageAmount:N2}");

        // Calculate and display total processing fees
    //    Console.WriteLine(
    //$"Total Processing Fees: {processor.CalculateTotalProcessingFees():N2}");

        //Display Valid transactions
        Console.WriteLine();
        Console.WriteLine("========== VALID TRANSACTIONS WITH FEES ==========");

        foreach (Transaction transaction in processor.ValidTransactions)
        {
            Console.WriteLine(
                $"{transaction.GetTransactionType()} | {transaction.TransactionId} | {transaction.VendorName} | {transaction.Amount:N2} | {transaction.CalculateProcessingFee():N2}");
        }

        // Display rejected transactions
        Console.WriteLine();
        Console.WriteLine("========== REJECTED TRANSACTIONS ==========");

        foreach (Transaction transaction in processor.RejectedTransactions)
        {
            Console.WriteLine(
                $"{transaction.GetTransactionType()} | {transaction.TransactionId} | {transaction.VendorName} | {transaction.Amount:N2}");
        }

        // Display high-value transactions
        Console.WriteLine();
        Console.WriteLine("========== HIGH-VALUE TRANSACTIONS WITH FEES ==========");

        foreach (Transaction transaction in processor.HighValueTransactions)
        {
            Console.WriteLine(
                $"{transaction.GetTransactionType()} | {transaction.TransactionId} | {transaction.VendorName} | {transaction.Amount:N2} | {transaction.CalculateProcessingFee():N2}");
        }

        // Display vendor-wise totals
        Console.WriteLine();
        Console.WriteLine("========== VENDOR-WISE TOTALS ==========");

        foreach (var vendor in processor.TotalValidAmountsPerVendor)
        {
            Console.WriteLine($"{vendor.Key}: {vendor.Value:N2}");
        }

        // Display processing fees by type
        Console.WriteLine();
        Console.WriteLine("========== PROCESSING FEES ==========");

        Console.WriteLine(
    $"{"Type",-20}{"Valid amount",18}{"Fee",12}");

        Console.WriteLine("----------------------------------------------");

        foreach (var transactionType in processor.TotalAmountsByType.Keys)
        {
            Console.WriteLine(
                $"{transactionType,-20}" +
                $"{processor.TotalAmountsByType[transactionType],18:N2}" +
                $"{processor.TotalProcessingFeesByType[transactionType],12:N2}");
        }

        Console.WriteLine("----------------------------------------------");

        Console.WriteLine(
            $"{"Total",-20}{processor.TotalAmount,18:N2}{processor.CalculateTotalProcessingFees(),12:N2}");


        // Display highest transaction
        Console.WriteLine();
        Console.WriteLine("========== HIGHEST VALID TRANSACTION WITH FEES ==========");

        if (processor.HighestValidTransaction is Transaction highest)
        {
            Console.WriteLine(
                $"{highest.TransactionId} | {highest.VendorName} | {highest.Amount:N2} | {highest.CalculateProcessingFee():N2}");
        }
        else
        {
            Console.WriteLine("No valid transactions available.");
        }

        //demonstrating object independence behaviour.
        //TransactionProcessor newProcessor = new TransactionProcessor(validator);

        TransactionProcessor newProcessor = new TransactionProcessor(advancedTransactionValidator);
        Console.WriteLine($"Total Records Received in processor: {processor.AllTransactions.Count}");
        Console.WriteLine($"Total Records Received in newProcessor: {newProcessor.AllTransactions.Count}");

        // Search transaction
        Console.WriteLine();
        Console.Write("Enter Transaction ID to search: ");

        string searchId = (Console.ReadLine() ?? string.Empty).Trim();

        List<Transaction> searchResults = processor.SearchTransactions(searchId);

        if (searchResults.Count > 0)
        {
            foreach (Transaction transaction in searchResults)
            {
                string status = processor.IsRejected(transaction)
                    ? "Rejected"
                    : "Accepted";

                Console.WriteLine(
                    $"{transaction.TransactionId} | " +
                    $"{transaction.VendorName} | " +
                    $"{transaction.Amount:N2} | {status}");
            }
        }
        else
        {
            Console.WriteLine("Transaction not found.");
        }

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("         PROCESSING COMPLETED");
        Console.WriteLine("==========================================");
    }
}