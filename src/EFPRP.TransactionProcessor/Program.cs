using EFPRP.TransactionProcessor.Exceptions;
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


        Console.WriteLine("\n------------------------- LINQ PRACTICE --------------------------");

        var transactionsAbove5000 =
            processor.GetTransactionsAboveAmount(5000);

        foreach (var transaction in transactionsAbove5000)
        {
            Console.WriteLine(
                $"{transaction.TransactionId} - {transaction.Amount:N2}");
        }

        Console.WriteLine("\n--- TOP 3 TRANSACTIONS ---");

        var topThree = processor.GetTopTransactions(3);

        foreach (var transaction in topThree)
        {
            Console.WriteLine(
                $"{transaction.TransactionId} - {transaction.Amount:N2}");
        }

        Console.WriteLine("\n--- VENDOR WISE TOTALS ---");

        var vendorTotals = processor.GetVendorWiseTransactionTotals();

        foreach (var vendor in vendorTotals)
        {
            Console.WriteLine($"{vendor.Key}: {vendor.Value:N2}");
        }

        //Retrieve all valid transactions with amount greater than 10,000 using Where()
        Console.WriteLine("\n--- VALID TRANSACTIONS ABOVE 10,000 ---");
        var transactionsAbove10000 = processor.GetTransactionsAboveAmount(10000);

        foreach (var transaction in transactionsAbove10000)
        {
            Console.WriteLine(
                $"{transaction.TransactionId} - {transaction.Amount:N2}");
        }

        //Use Select() to retrieve only TransactionId, VendorName, and Amount of valid transactions
        Console.WriteLine("\n--- SELECTED FIELDS ---");
        var selectedFields = processor.GetSelectedFields();

        foreach (var item in selectedFields)
        {
            Console.WriteLine($"{item.TransactionId} - {item.VendorName} - {item.Amount:N2}");
        }

        //Display all valid transactions sorted by Amount in descending order using OrderByDescending()
        Console.WriteLine("\n--- SORTED TRANSACTIONS ---");
        var sortedTransactions = processor.GetValidTransactionsSortedByAmount();

        foreach (var transaction in sortedTransactions)
        {
            Console.WriteLine($"{transaction.TransactionId} - {transaction.Amount:N2}");
        }

        //Use GroupBy() and Count() to calculate how many valid transactions each vendor has
        Console.WriteLine("\n--- VENDOR TRANSACTION COUNTS ---");
        var vendorTransactionCounts = processor.GetVendorWiseTransactionCounts();

        foreach (var item in vendorTransactionCounts)
        {
            Console.WriteLine($"{item.Key}: {item.Value}");
        }

        //Find the highest-value valid transaction using OrderByDescending() and FirstOrDefault().
        Console.WriteLine("\n--- HIGHEST-VALUE TRANSACTION ---");
        var highestValueTransaction = processor.GetHighestValueTransaction();
        if (highestValueTransaction != null)
        {
            Console.WriteLine($"{highestValueTransaction.TransactionId} - {highestValueTransaction.Amount:N2}");
        }

        // Use Any() to check whether any valid transaction exceeds ₹20,000, and All() to check whether all valid transactions have positive amounts.
        Console.WriteLine("\n--- TRANSACTION CHECKS ---");
        var anyAbove20000 = processor.AnyTransactionsExceedAmount(20000);
        var allHavePositiveAmounts = processor.AllTransactionsHavePositiveAmounts();

        Console.WriteLine($"Any transaction above 20,000: {anyAbove20000}");
        Console.WriteLine($"All transactions have positive amounts: {allHavePositiveAmounts}");

        //Find duplicate transaction IDs using GroupBy() and Where()
        Console.WriteLine("\n--- DUPLICATE TRANSACTIONS ---");
        var duplicateTransactions = processor.FindDuplicateTransactionIds();

        if (duplicateTransactions.Count > 0)
        {
            foreach (var transactionId in duplicateTransactions)
            {
                Console.WriteLine($"Duplicate Transaction ID: {transactionId}");
            }
        }
        else
        {
            Console.WriteLine("No duplicate transaction IDs found.");
        }

        //Find the top 3 valid transactions belonging to vendor ABC, sorted by amount in descending order.
        Console.WriteLine("\n--- TOP 3 TRANSACTIONS FOR VENDOR ABC ---");
        var topTransactions = processor.GetTopTransactionsByVendor("ABC", 3);
        foreach (var transaction in topTransactions)
        {
            Console.WriteLine($"{transaction.TransactionId} - {transaction.Amount:N2}");
        }

        Console.WriteLine("\n---------------LINQ PRACTICE COMPLETED----------------");

        //Exception Handling: Demonstrate exception handling for unexpected errors during transaction processing
        //Implement CalculateTransactionFeeSafely() in TransactionProcessor and catch the custom exception in Program.cs
        Console.WriteLine("\n--- EXCEPTION HANDLING DEMONSTRATION ---");
        try
        {
            decimal fee = processor.CalculateTransactionFeeSafely(
                processor.ValidTransactions[0]);

            Console.WriteLine($"Processing Fee: {fee:N2}");
        }
        catch (TransactionProcessingException ex)
        {
            Console.WriteLine($"Transaction ID: {ex.TransactionId}");
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Original error: {ex.InnerException?.Message}");
        }

        //Write a try-catch-finally example that handles DivideByZeroException
        Console.WriteLine("\n--- TRY-CATCH-FINALLY DEMONSTRATION ---");
        try
        {
            int numerator = 10;
            int denominator = 0;
            int result = numerator / denominator; // This will throw DivideByZeroException
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Finally block executed.");
        }

        //Use decimal.TryParse() to accept transaction amounts from the console and reject invalid input without throwing an exception.
        Console.WriteLine("\n--- DECIMAL TRY PARSE DEMONSTRATION ---");
        Console.Write("Enter transaction amount: ");
        string input = Console.ReadLine() ?? string.Empty;
        if (decimal.TryParse(input, out decimal amount))
        {
            Console.WriteLine($"Parsed Amount: {amount:N2}");
        }
        else
        {
            Console.WriteLine("Rejected: Invalid transaction amount entered.");
        }

        //Handle FormatException and DivideByZeroException separately, followed by a general Exception catch.
        Console.WriteLine("\n--- EXCEPTION HANDLING DEMONSTRATION WITH MULTIPLE CATCH BLOCKS ---");
        try
        {
            Console.Write("Enter transaction amount: ");

            string stringInput = Console.ReadLine() ?? string.Empty;

            decimal decimalAmount = decimal.Parse(stringInput);

            decimal processingFee = decimalAmount / 0m;

            Console.WriteLine($"Processing fee: {processingFee}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Format Error: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Divide by Zero Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }

        //Create a method that throws ArgumentException when a transaction amount is zero or negative. Include the parameter name
        try
        {

            // This will throw ArgumentException
            processor.ValidateTransactionAmount(processor.AllTransactions[3]);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Argument Error: {ex.Message}");
        }
    }
}