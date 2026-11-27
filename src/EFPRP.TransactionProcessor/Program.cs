
using System;
using System.Collections.Generic;
using System.Linq;

// Transaction model
class Transaction
{
    public string TransactionId { get; set; } = string.Empty;

    public string VendorName { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}

// Application starts here
class Program
{
    static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine(" ENTERPRISE FILE PROCESSING PLATFORM");
        Console.WriteLine(" TRANSACTION PROCESSING ENGINE");
        Console.WriteLine("==========================================");

        // Step 1: Create transaction collection

        List<Transaction> transactions = new List<Transaction>
        {
            new Transaction { TransactionId = "TXN1001", VendorName = "ABC", Amount = 1000m },
            new Transaction { TransactionId = "TXN1002", VendorName = "ABC", Amount = 2500m },
            new Transaction { TransactionId = "TXN1003", VendorName = "XYZ", Amount = 5000m },
            new Transaction { TransactionId = "TXN1004", VendorName = "ABC", Amount = -500m },
            new Transaction { TransactionId = "TXN1005", VendorName = "XYZ", Amount = 10000m },
            new Transaction { TransactionId = "TXN1002", VendorName = "ABC", Amount = 2500m },
            new Transaction { TransactionId = "TXN1006", VendorName = "PQR", Amount = 750m }
        };

        //Enhancement: Adding more transactions for testing
        transactions.AddRange(
        [
            new Transaction { TransactionId = "TXN1007", VendorName = "LMN", Amount = 3000m },
            new Transaction { TransactionId = "TXN1008", VendorName = "LMN", Amount = 4000m },
            new Transaction { TransactionId = "TXN1003", VendorName = "XYZ", Amount = 2000m },
            new Transaction { TransactionId = "TXN1010", VendorName = "PQR", Amount = -200m },
            new Transaction { TransactionId = "TXN1011", VendorName = "ABC", Amount = 6500m }
        ]);

        //Enhancement: Comparing Lists v/s Dictionaries
        List<string> vendorIDs = ["ABC", "XYZ", "PQR", "LMN", "DEF"];

        Dictionary<string, string> vendorDictionary = new Dictionary<string, string>
        {
            { "ABC", "Vendor ABC" },
            { "XYZ", "Vendor XYZ" },
            { "PQR", "Vendor PQR" },
            { "LMN", "Vendor LMN" },
            { "DEF", "Vendor DEF" }
        };

        Console.WriteLine(
    $"Vendor found in List: {vendorIDs.Contains("ABC")}");

        Console.WriteLine(
            $"Vendor found in Dictionary: {vendorDictionary.ContainsKey("ABC")}");

        // Step 2: Initialize collections for processing

        Dictionary<string, Transaction> encounteredTransactions = new();

        //enhancement for calculating total valid transaction amount per vendor
        Dictionary<string, decimal> totalValidAmountsPerVendor = new();

        //enhancement for finding highest valid transaction
        Transaction? highestValidTransaction = null;

        List<Transaction> validTransactions = new();

        List<Transaction> rejectedTransactions = new();

        List<Transaction> highValueTransactions = new();

        decimal totalAmount = 0m;

        const decimal HighValueThreshold = 5000m;

        // Step 3: Process each transaction

        foreach (Transaction transaction in transactions)
        {
            Console.WriteLine();
            Console.WriteLine($"Processing: {transaction.TransactionId}");

            // Check duplicate transaction ID

            if (encounteredTransactions.ContainsKey(transaction.TransactionId))
            {
                Console.WriteLine("Rejected: Duplicate transaction ID.");

                rejectedTransactions.Add(transaction);

                continue;
            }

            // Store transaction ID in dictionary

            encounteredTransactions.Add(transaction.TransactionId, transaction);

            // Validate transaction amount

            if (transaction.Amount <= 0)
            {
                Console.WriteLine("Rejected: Invalid transaction amount.");

                rejectedTransactions.Add(transaction);

                continue;
            }

            // Transaction is valid

            validTransactions.Add(transaction);

            totalAmount += transaction.Amount;

            Console.WriteLine("Accepted: Transaction processed.");

            // Identify high-value transactions

            if (transaction.Amount >= HighValueThreshold)
            {
                highValueTransactions.Add(transaction);

                Console.WriteLine("Warning: High-value transaction detected.");
            }

            // Enhancement: Update vendor total amount
            totalValidAmountsPerVendor.TryAdd(transaction.VendorName, 0m);
            totalValidAmountsPerVendor[transaction.VendorName] += transaction.Amount;

        }

        //Enhancement: Highest Valid Transaction
        highestValidTransaction = validTransactions.
            OrderByDescending(t => t.Amount)
            .FirstOrDefault();

        // Step 4: Calculate average transaction amount

        decimal averageAmount = validTransactions.Count > 0
            ? totalAmount / validTransactions.Count
            : 0m;

        // Step 5: Display processing summary

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("          PROCESSING SUMMARY");
        Console.WriteLine("==========================================");

        Console.WriteLine($"Total Records Received: {transactions.Count}");

        Console.WriteLine($"Valid Transactions: {validTransactions.Count}");

        Console.WriteLine($"Rejected Transactions: {rejectedTransactions.Count}");

        Console.WriteLine($"High-Value Transactions: {highValueTransactions.Count}");

        Console.WriteLine($"Total Valid Transaction Amount: {totalAmount:N2}");

        Console.WriteLine($"Average Transaction Amount: {averageAmount:N2}");

        // Step 6: Display rejected records

        Console.WriteLine();
        Console.WriteLine("========== REJECTED TRANSACTIONS ==========");

        foreach (Transaction transaction in rejectedTransactions)
        {
            Console.WriteLine(
                $"{transaction.TransactionId} | {transaction.VendorName} | {transaction.Amount:N2}"
            );
        }

        // Step 7: Display high-value records

        Console.WriteLine();
        Console.WriteLine("========== HIGH-VALUE TRANSACTIONS ==========");

        foreach (Transaction transaction in highValueTransactions)
        {
            Console.WriteLine(
                $"{transaction.TransactionId} | {transaction.VendorName} | {transaction.Amount:N2}"
            );
        }

        //Enhancement: Display total valid transaction amount per vendor

        Console.WriteLine();
        Console.WriteLine("========== TOTAL VALID TRANSACTION AMOUNT PER VENDOR ==========");

        foreach (var kvp in totalValidAmountsPerVendor)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value:N2}");
        }

        //Enhancement: Display highest valid transaction

        Console.WriteLine();
        Console.WriteLine("========== HIGHEST VALID TRANSACTION ==========");
        if (highestValidTransaction != null)
        {
            Console.WriteLine(
                $"Transaction ID: {highestValidTransaction.TransactionId} | " +
                $"Vendor: {highestValidTransaction.VendorName} | " +
                $"Amount: {highestValidTransaction.Amount:N2}");
        }
        else
        {
            Console.WriteLine("No valid transactions available.");
        }

        // Enhancement: Search for a transaction by ID
        Console.WriteLine();
        Console.WriteLine("========== SEARCH TRANSACTION ==========");

        Console.Write("Enter the Transaction ID to search: ");

        string searchTransactionId =
            (Console.ReadLine() ?? string.Empty).Trim();

        var matchingTransactions = transactions
            .Where(t => t.TransactionId.Equals(
                searchTransactionId,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matchingTransactions.Count > 0)
        {
            foreach (Transaction transaction in matchingTransactions)
            {
                bool isRejected = rejectedTransactions.Contains(transaction);

                string status = isRejected ? "Rejected" : "Accepted";

                Console.WriteLine(
                    $"Transaction Found: {transaction.TransactionId} | " +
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