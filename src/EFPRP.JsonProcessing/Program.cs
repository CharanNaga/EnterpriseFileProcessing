using System.Globalization;
using Transaction = EFPRP.JsonProcessing.Models.Transaction;
using EFPRP.JsonProcessing.Services;
using System.Text.Json;
using EFPRP.JsonProcessing.Models;

namespace EFPRP.JsonProcessing;

public class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(" ENTERPRISE FILE PROCESSING PLATFORM");
        Console.WriteLine(" JSON TRANSACTION PROCESSING");
        Console.WriteLine("========================================");

        // Resolve the project root directory.
        string projectRootDirectory = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

        // Define application directories.
        string inputDirectory = Path.Combine(
            projectRootDirectory,
            "Input");

        string outputDirectory = Path.Combine(
            projectRootDirectory,
            "Output");

        string archiveDirectory = Path.Combine(
            outputDirectory,
            "Archive");

        string processedArchiveDirectory = Path.Combine(
            archiveDirectory,
            "Processed");

        // Create required directories.
        Directory.CreateDirectory(inputDirectory);
        Directory.CreateDirectory(outputDirectory);
        Directory.CreateDirectory(processedArchiveDirectory);

        Console.WriteLine();
        Console.WriteLine($"Project root: {projectRootDirectory}");

        // Define the vendor JSON input file.
        string vendorFilePath = Path.Combine(
            inputDirectory,
            "VendorTransactions.json");

        // Create sample JSON file if it does not exist.
        CreateSampleVendorJsonFile(vendorFilePath);

        Console.WriteLine();
        Console.WriteLine("Starting JSON vendor file processing...");

        JsonProcessingService jsonProcessingService = new();

        using CancellationTokenSource cts = new();

        // Cancel processing if it exceeds 15 seconds.
        cts.CancelAfter(TimeSpan.FromSeconds(15));

        bool isProcessed = await jsonProcessingService.ProcessVendorFileAsync(
            vendorFilePath,
            outputDirectory,
            cts.Token);

        if (isProcessed)
        {
            ArchiveProcessedVendorFile(
                vendorFilePath,
                processedArchiveDirectory);

            Console.WriteLine();
            Console.WriteLine("Vendor JSON file archived successfully.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(
                "Vendor JSON file was not archived because processing did not complete successfully.");
        }

        Console.WriteLine();

        Console.WriteLine("Basic Serialization Exercise");
        Transaction transaction = new()
        {
            TransactionId = "TXN3001",
            VendorName = "ABC",
            Amount = 5000
        };

        //Serialize the transaction object to JSON
        string formattedJsonTransaction = JsonSerializer.Serialize(transaction, new JsonSerializerOptions { WriteIndented = true });

        Console.WriteLine("Serialized Transaction Object:");
        Console.WriteLine("========================================");
        Console.WriteLine(formattedJsonTransaction);
        Console.WriteLine("========================================");


        Console.WriteLine("Basic Deserialization Exercise");
        string jsonTransactionString = """
        [
            {
                "transactionId": "TXN3002",
                "vendorName": "XYZ",
                "amount": 7500
            },
            {
               "transactionId": "TXN3003",
                "vendorName": "PQR",
                "amount": 10000
            }
        ]
        """;

        //Deserialize the JSON string to a list of Transaction objects
        List<Transaction>? transactions = JsonSerializer.Deserialize<List<Transaction>>(jsonTransactionString);
        if (transactions != null)
        {
            Console.WriteLine("Deserialized Transaction Objects:");
            Console.WriteLine("========================================");
            foreach (var txn in transactions)
            {
                Console.WriteLine($"Transaction ID: {txn.TransactionId}, Vendor Name: {txn.VendorName}");
            }
            decimal? totalAmount = transactions.Sum(t => t.Amount);
            Console.WriteLine($"Total Amount: {(totalAmount.HasValue ? totalAmount.Value.ToString() : "N/A")}");
            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("Failed to deserialize the JSON string.");
        }
        Console.WriteLine();

        Console.WriteLine("Nested JSON Exercise");

        Transaction vendorDetailedTransaction = new()
        {
            TransactionId = "TXN3004",
            VendorName = "LMN",
            Amount = 12000,
            VendorDetails = new VendorDetails
            {
                Country = "Canada",
                Email = "lmn@example.com"
            }
        };

        string vendorDetailedTransactionJson = JsonSerializer.Serialize(vendorDetailedTransaction, new JsonSerializerOptions {WriteIndented = true });
        Console.WriteLine("Serialized Vendor Detailed Transaction Object:");
        Console.WriteLine(vendorDetailedTransactionJson);

        Transaction? deserializedVendorDetailedTransaction = JsonSerializer.Deserialize<Transaction>(vendorDetailedTransactionJson);
        if(deserializedVendorDetailedTransaction != null)
        {
            Console.WriteLine("Deserialized Vendor Detailed Transaction Object:");
            Console.WriteLine($"Transaction ID: {deserializedVendorDetailedTransaction.TransactionId}, Vendor Name: {deserializedVendorDetailedTransaction.VendorName}, Amount: {deserializedVendorDetailedTransaction.Amount}");
            Console.WriteLine($"Country: {deserializedVendorDetailedTransaction.VendorDetails?.Country}, Email: {deserializedVendorDetailedTransaction.VendorDetails?.Email}");
        }
        else
        {
            Console.WriteLine("Failed to deserialize the vendor detailed transaction JSON.");
        }

        Console.WriteLine();

        Console.WriteLine("Case insensitive JSON Properties Exercise:");

        string caseInsensitiveJson = """
        {
            "TRANSACTIONID": "TXN3005",
            "VENDORNAME": "OPQ",
            "AMOUNT": 15000
        }
        """;

        Transaction? caseInsensitiveTransaction = JsonSerializer.Deserialize<Transaction>(caseInsensitiveJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Console.WriteLine("Deserialized CaseInsensitive Transaction Object: ");
        Console.WriteLine($"Transaction ID: {caseInsensitiveTransaction?.TransactionId}, Vendor Name: {caseInsensitiveTransaction?.VendorName}, Amount: {caseInsensitiveTransaction?.Amount}");
        Console.WriteLine();

        Console.WriteLine("Malformed JSON Exercise");

        string malformedJson = """
        {
            "transactionId": "TXN3006",
            "vendorName": "RST",
            "amount": 20000,
        """;

        try
        {
            Transaction? malformedJsonTransaction = JsonSerializer.Deserialize<Transaction>(malformedJson);
        }
        catch(JsonException ex)
        {
            Console.WriteLine("Error deserializing malformed JSON: " + ex.Message);
        }
        Console.WriteLine();
        Console.WriteLine(" APPLICATION EXECUTION COMPLETED");
        Console.WriteLine("========================================");
    }

    private static void CreateSampleVendorJsonFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            Console.WriteLine();
            Console.WriteLine(
                "Existing vendor JSON file found. Using the existing file.");

            return;
        }

        string sampleJson =
            """
            [
              {
                "transactionId": "TXN2001",
                "vendorName": "ABC",
                "amount": 1500,
                "vendorDetails": {
                  "country": "India",
                  "email": "abc@example.com"
                }
              },
              {
                "transactionId": "TXN2002",
                "vendorName": "XYZ",
                "amount": 2500,
                "vendorDetails": {
                  "country": "USA",
                  "email": "xyz@example.com"
                }
              },
              {
                "transactionId": "TXN2003",
                "vendorName": "PQR",
                "amount": 0
              },
              {
                "transactionId": "TXN2004",
                "vendorName": "ABC",
                "amount": 4500
              },
              {
                "transactionId": "TXN2001",
                "vendorName": "ABC",
                "amount": 9500
              },
              {
                "transactionId": "TXN2005",
                "vendorName": "LMN",
                "amount": -3500,
                "vendorDetails": {
                  "country": "USA",
                  "email": "xyz@example.com"
                }
              },
              {
                  "transactionId": "TXN2006",
                  "vendorName": "LMN"
              }
            ]
            """;

        File.WriteAllText(filePath, sampleJson);

        Console.WriteLine();
        Console.WriteLine($"Sample vendor JSON file created: {filePath}");
    }

    private static void ArchiveProcessedVendorFile(
        string sourceFilePath,
        string archiveDirectory)
    {
        if (!File.Exists(sourceFilePath))
        {
            Console.WriteLine("Source vendor JSON file no longer exists.");
            return;
        }

        Directory.CreateDirectory(archiveDirectory);

        string timestamp = DateTime.UtcNow.ToString(
            "yyyyMMdd_HHmmss_fff",
            CultureInfo.InvariantCulture);

        string archivedFileName =
            $"VendorTransactions_{timestamp}.json";

        string destinationPath = Path.Combine(
            archiveDirectory,
            archivedFileName);

        File.Move(
            sourceFilePath,
            destinationPath);

        Console.WriteLine($"Archived vendor file: {destinationPath}");
    }
}
