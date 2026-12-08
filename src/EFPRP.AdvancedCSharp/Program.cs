using EFPRP.AdvancedCSharp.Models;
using EFPRP.AdvancedCSharp.Services;
public class Program
{
    //Create a custom delegate named TransactionNotificationDelegate that accepts a string and returns void. 
    public delegate void TransactionNotificationDelegate(string message);

    static void Main(string[] args)
    {
        // 1. Create sample transactions.
        List<Transaction> transactions =
        [
            new("TXN1001", "ABC", 2500m),
            new("TXN1002", "XYZ", 6000m),
            new("TXN1003", "ABC", 4500m),
            new("TXN1004", "PQR", 8000m),
            new("TXN1005", "XYZ", 12000m),
            new("TXN1006", "ABC", 1500m),
            new("TXN1007", "PQR", 3000m),
            new("TXN1008", "XYZ", 7500m)
        ];


        // 2. Action demonstration.
        Console.WriteLine("\nACTION DEMONSTRATION");

        Action<string> displayMessage = message => Console.WriteLine(message);

        displayMessage("EFPRP transaction processing started.");

        // 3. Func demonstration.

        Console.WriteLine("\nFUNC DEMONSTRATION");

        Func<decimal, decimal> calculateFee = amount => amount * 0.02m;

        decimal fee = calculateFee(5000m);

        Console.WriteLine($"Processing Fee: {fee:N2}");


        // 4. Predicate demonstration.

        Console.WriteLine("\nPREDICATE DEMONSTRATION");

        Predicate<Transaction> isHighValue = transaction => transaction.Amount > 5000m;

        Console.WriteLine($"Is TXN1002 high value: {isHighValue(transactions[1])}");


        // 5. Custom delegate demonstration.

        Console.WriteLine("\nCUSTOM DELEGATE DEMONSTRATION");

        NotificationService notificationService = new();

        Action<string> notification = message => Console.WriteLine($"Email: {message}");

        notification += message => Console.WriteLine($"Teams: {message}");

        notification("Batch processing completed.");


        // 6. Event demonstration.

        Console.WriteLine("\nEVENT DEMONSTRATION");

        TransactionProcessor processor = new();

        processor.TransactionProcessed += notificationService.SendNotification;

        processor.TransactionProcessed += notificationService.WriteAuditLog;

        processor.ProcessTransaction(new Transaction("TXN1009", "ABC", 6500m));


        // 7. Advanced LINQ - SelectMany.

        Console.WriteLine("\nSELECTMANY DEMONSTRATION");

        var vendorFiles = new[]
        {
            new
            {
                Vendor = "ABC",
                TransactionIds = new[] { "TXN1001", "TXN1002" }
            },
            new
            {
                Vendor = "XYZ",
                TransactionIds = new[] { "TXN1003", "TXN1004" }
            }
        };

        var allTransactionIds = vendorFiles
            .SelectMany(v => v.TransactionIds)
            .ToList();

        foreach (var id in allTransactionIds)
        {
            Console.WriteLine(id);
        }


        // 8. Distinct and DistinctBy.

        Console.WriteLine("\nDISTINCT DEMONSTRATION");

        var uniqueVendors = transactions
            .Select(t => t.VendorName)
            .Distinct()
            .ToList();

        foreach (var vendor in uniqueVendors)
        {
            Console.WriteLine(vendor);
        }


        // 9. ToLookup.

        Console.WriteLine("\nTOLOOKUP DEMONSTRATION");

        var vendorLookup = transactions
            .ToLookup(t => t.VendorName);

        foreach (var transaction in vendorLookup["ABC"])
        {
            Console.WriteLine(transaction.TransactionId);
        }


        // 10. Aggregate.

        Console.WriteLine("\nAGGREGATE DEMONSTRATION");

        decimal totalAmount = transactions
            .Select(t => t.Amount)
            .Aggregate(0m, (total, amount) => total + amount);

        Console.WriteLine($"Total Amount: {totalAmount:N2}");


        // 11. Chunk.

        Console.WriteLine("\nCHUNK DEMONSTRATION");

        var batches = transactions.Chunk(3);

        int batchNumber = 1;

        foreach (var batch in batches)
        {
            Console.WriteLine($"Batch {batchNumber++}");

            foreach (var transaction in batch)
            {
                Console.WriteLine(transaction.TransactionId);
            }
        }

        //Assign two methods to the Custom Delegate - TransactionNotificationDelegate and invoke both
        Console.WriteLine("\nCUSTOM DELEGATE INVOCATION FOR TRANSACTION NOTIFICATIONS");
        TransactionNotificationDelegate transactionNotification = SendTeamsNotification;
        transactionNotification += SendSMSNotification;

        transactionNotification("Transaction TXN1010 has been processed successfully.");

        //Create an Action<Transaction> that displays transaction details. Test it with few transactions
        Console.WriteLine("\nACTION DELEGATE FOR DISPLAYING FEW TRANSACTION DETAILS");
        Action<Transaction> displayTransactionDetails = transaction =>
        {
            Console.WriteLine($"Transaction ID: {transaction.TransactionId}");
            Console.WriteLine($"Vendor Name: {transaction.VendorName}");
            Console.WriteLine($"Amount: {transaction.Amount:N2}");
        };

        var transactionsToDisplay = new[]
        {
            new Transaction("TXN1010", "ABC", 7000m),
            new Transaction("TXN1011", "XYZ", 5000m),
            new Transaction("TXN1012", "DEF", 3000m),
            new Transaction("TXN1013", "ABC", 10000m),
            new Transaction("TXN1014", "DEF", 3500m),
            new Transaction("TXN1012", "XYZ", -5500m),
            new Transaction("TXN1016", "DEF", 7000m),
            new Transaction("TXN1017", "XYZ", 3000m),
            new Transaction("TXN1011", "ABC", -2000m),
            new Transaction("TXN1019", "DEF", 4000m),
            new Transaction("TXN1020", "XYZ", 3200m),
            new Transaction("TXN1010", "ABC", -4500m)
        };

        foreach (var tx in transactionsToDisplay)
        {
            displayTransactionDetails(tx);
        }

        //Create a Func<Transaction, decimal> that calculates a 2% processing fee. Display the fee for every transaction
        Console.WriteLine("\nFUNC DELEGATE FOR CALCULATING 2% PROCESSING FEE FOR EVERY TRANSACTION");
        Func<Transaction, decimal> calculateProcessingFee = transaction => transaction.Amount * 0.02m;
        var validTransactions = transactionsToDisplay.Where(t => t.Amount > 0).ToList();

        foreach (var tx in validTransactions)
        {
            decimal processingFee = calculateProcessingFee(tx);
            Console.WriteLine($"Processing Fee for {tx.TransactionId}: {processingFee:N2}");
        }

        //Create a Predicate<Transaction> that identifies transactions above 5,000. Use it to filter your transaction collection
        Console.WriteLine("\nPREDICATE DELEGATE FOR FILTERING TRANSACTIONS ABOVE $5,000");
        Predicate<Transaction> isHighValuedTransaction = transaction => transaction.Amount > 5000m;
        var highValueTransactions = transactionsToDisplay.
            Where(transaction => isHighValuedTransaction(transaction)).
            ToArray();

        Console.WriteLine("High-Value Transactions (Above $5,000):");
        foreach (var tx in highValueTransactions)
        {
            Console.WriteLine($" - {tx.TransactionId}: {tx.Amount:N2}");
        }

        //subscribe a notification service for rejected transactions
        Console.WriteLine("\nEVENT DEMONSTRATION FOR REJECTED TRANSACTIONS");
        processor.TransactionRejected += notificationService.SendRejectionNotification;
        processor.TransactionRejected += notificationService.WriteRejectionAuditLog;
        processor.ProcessTransaction(new Transaction("TXN1022", "XYZ", -1000m));

        //Use SelectMany() to flatten three vendor files, each containing multiple transaction IDs.
        Console.WriteLine("\nSELECTMANY DEMONSTRATION FOR FLATTENING VENDOR FILES");

        var vendorUploadedTransactionFiles = new[]
        {
            new
            {
                Vendor = "PQR",
                TransactionIds = new[] { "TXN3000", "TXN3001" }
            },
            new
            {
                Vendor = "MNO",
                TransactionIds = new[] { "TXN3003", "TXN3004" }
            },
            new
            {
                Vendor = "STU",
                TransactionIds = new[] { "TXN3005", "TXN3006" }
            }
        };

        var allVendorTransactionIds = vendorUploadedTransactionFiles
            .SelectMany(v => v.TransactionIds)
            .ToList();

        foreach (var id in allVendorTransactionIds)
        {
            Console.WriteLine(id);
        }

        //Use DistinctBy() to identify unique transactions by TransactionId. Also create a separate duplicate-reporting implementation.
        Console.WriteLine("\nDISTINCTBY DEMONSTRATION FOR UNIQUE TRANSACTIONS BY TRANSACTIONID");
        var uniqueTransactionsById = transactionsToDisplay
            .DistinctBy(t => t.TransactionId)
            .ToList();

        Console.WriteLine("Unique Transactions by TransactionId:");
        foreach (var tx in uniqueTransactionsById)
        {
            Console.WriteLine($" - {tx.TransactionId}: {tx.Amount:N2}");
        }

        Console.WriteLine("\nDuplicate Transactions Report:");
        var duplicateTransactions = transactionsToDisplay
            .GroupBy(t => t.TransactionId)
            .Where(g => g.Count() > 1)
            .SelectMany(g => g)
            .ToList();

        foreach (var tx in duplicateTransactions)
        {
            Console.WriteLine($" - {tx.TransactionId}: {tx.Amount:N2}");
        }

        //Use ToLookup() to retrieve transactions by vendor and Aggregate() to calculate total amounts per vendor.
        Console.WriteLine("\nTOLOOKUP DEMONSTRATION FOR RETRIEVING TRANSACTIONS BY VENDOR");
        var vendorTransactionLookup = transactionsToDisplay
            .ToLookup(t => t.VendorName);

        foreach (var transaction in vendorTransactionLookup["XYZ"])
        {
            Console.WriteLine(transaction.TransactionId);
        }
        //Use Aggregate() to calculate total amounts per vendor.
        Console.WriteLine("\nAGGREGATE DEMONSTRATION FOR CALCULATING TOTAL AMOUNTS PER VENDOR");
        var totalAmountsPerVendor = transactionsToDisplay
            .Where(t => t.Amount > 0)
            .GroupBy(t => t.VendorName)
            .Select(g => new
            {
                Vendor = g.Key,
                TotalAmount = g.Aggregate(0m, (total, transaction) => total + transaction.Amount)
            })
            .ToList();
        Console.WriteLine("Total Amounts Per Vendor:");
        foreach (var vendor in totalAmountsPerVendor)
        {
            Console.WriteLine($" - {vendor.Vendor}: {vendor.TotalAmount:N2}");
        }
        //Use Chunk(3) to divide 12 transactions into batches. Display each batch number and its transaction IDs.
        Console.WriteLine("\nCHUNK DEMONSTRATION FOR DIVIDING TRANSACTIONS INTO BATCHES OF 3");
        var transactionBatches = transactionsToDisplay.Chunk(3);

        int batchCount = 1;

        foreach (var batch in transactionBatches)
        {
            Console.WriteLine($"Batch - {batchCount++}");

            foreach (var transaction in batch)
            {
                Console.WriteLine(transaction.TransactionId);
            }
        }
        Console.WriteLine("End of Program Execution. Press any key to exit.");
        Console.ReadKey();
    }

    static void SendTeamsNotification(string message)
    {
        Console.WriteLine($"Teams Notification: {message}");
    }

    static void SendSMSNotification(string message)
    {
        Console.WriteLine($"SMS Notification: {message}");
    }
}