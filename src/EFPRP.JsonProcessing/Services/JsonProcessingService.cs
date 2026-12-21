
using System.Text.Json;
using EFPRP.JsonProcessing.Models;

namespace EFPRP.JsonProcessing.Services;

public class JsonProcessingService
{
    private readonly JsonSerializerOptions jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<bool> ProcessVendorFileAsync(
        string filePath,
        string outputDirectory,
        CancellationToken cancellationToken)
    {
        string? stagingDirectory = null;

        try
        {
            if (!ValidateFile(filePath))
            {
                return false;
            }

            Directory.CreateDirectory(outputDirectory);

            string archiveDirectory = Path.Combine(
                outputDirectory,
                "Archive");

            Directory.CreateDirectory(archiveDirectory);

            string executionId = DateTime.UtcNow.ToString(
                "yyyyMMdd_HHmmss_fff");

            stagingDirectory = Path.Combine(
                outputDirectory,
                $".staging_{executionId}");

            Directory.CreateDirectory(stagingDirectory);

            // Deserialize the JSON file into transaction objects.
            List<Transaction?> transactions;

            await using (FileStream stream = new(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true))
            {
                List<Transaction?>? result =
                    await JsonSerializer.DeserializeAsync<List<Transaction?>>(
                        stream,
                        jsonOptions,
                        cancellationToken);

                if (result is null)
                {
                    Console.WriteLine(
                        "The JSON file does not contain a transaction array.");

                    return false;
                }

                transactions = result;
            }

            cancellationToken.ThrowIfCancellationRequested();

            List<Transaction> validTransactions = new();

            List<RejectedTransaction> rejectedTransactions = new();

            HashSet<string> receivedTransactionIds = new(
                StringComparer.OrdinalIgnoreCase);

            // Validate every transaction.
            foreach (Transaction? transaction in transactions)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string? rejectionReason = ValidateTransaction(
                    transaction,
                    receivedTransactionIds);

                if (rejectionReason is not null)
                {
                    rejectedTransactions.Add(
                        CreateRejectedTransaction(
                            transaction,
                            rejectionReason));

                    continue;
                }

                validTransactions.Add(transaction!);
            }

            // Generate processing summary.
            ProcessingSummary processingSummary =
                GenerateProcessingSummary(
                    validTransactions,
                    rejectedTransactions);

            // Create the valid transactions report.
            ValidTransactionsReport validReport = new()
            {
                Summary = processingSummary,
                Transactions = validTransactions
            };

            // Generate report file paths in the staging directory.
            string stagedValidReport = Path.Combine(
                stagingDirectory,
                "ValidTransactions.json");

            string stagedRejectedReport = Path.Combine(
                stagingDirectory,
                "RejectedTransactions.json");

            // Write valid transactions and processing summary.
            await WriteJsonFileAsync(
                stagedValidReport,
                validReport,
                cancellationToken);

            // Write rejected transactions.
            await WriteJsonFileAsync(
                stagedRejectedReport,
                rejectedTransactions,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            // Define final report paths.
            string finalValidReport = Path.Combine(
                outputDirectory,
                "ValidTransactions.json");

            string finalRejectedReport = Path.Combine(
                outputDirectory,
                "RejectedTransactions.json");

            // Archive previous reports if they exist.
            bool previousReportsExist =
                File.Exists(finalValidReport) ||
                File.Exists(finalRejectedReport);

            if (previousReportsExist)
            {
                string previousReportsDirectory = Path.Combine(
                    archiveDirectory,
                    executionId);

                Directory.CreateDirectory(previousReportsDirectory);

                if (File.Exists(finalValidReport))
                {
                    File.Move(
                        finalValidReport,
                        Path.Combine(
                            previousReportsDirectory,
                            "ValidTransactions.json"));
                }

                if (File.Exists(finalRejectedReport))
                {
                    File.Move(
                        finalRejectedReport,
                        Path.Combine(
                            previousReportsDirectory,
                            "RejectedTransactions.json"));
                }
            }

            // Publish the newly generated reports.
            File.Move(
                stagedValidReport,
                finalValidReport,
                overwrite: true);

            File.Move(
                stagedRejectedReport,
                finalRejectedReport,
                overwrite: true);

            // Display processing summary.
            Console.WriteLine();
            Console.WriteLine("JSON vendor file processing completed.");
            Console.WriteLine("----------------------------------------");

            Console.WriteLine(
                $"Total transactions: {transactions.Count}");

            Console.WriteLine(
                $"Valid transactions: {processingSummary.TotalValidTransactions}");

            Console.WriteLine(
                $"Rejected transactions: {processingSummary.TotalRejectedTransactions}");

            Console.WriteLine(
                $"Total valid transaction amount: {processingSummary.TotalValidTransactionAmount:F2}");

            Console.WriteLine();
            Console.WriteLine("Vendor-wise transaction totals:");
            Console.WriteLine("--------------------------------");

            foreach (VendorTransactionTotal vendor in
                     processingSummary.VendorWiseTotals)
            {
                Console.WriteLine(
                    $"Vendor: {vendor.VendorName}, " +
                    $"Transactions: {vendor.TransactionCount}, " +
                    $"Total Amount: {vendor.TotalTransactionAmount:F2}");
            }

            Console.WriteLine();
            Console.WriteLine($"Valid report: {finalValidReport}");
            Console.WriteLine($"Rejected report: {finalRejectedReport}");

            return true;
        }
        catch (JsonException ex)
        {
            Console.WriteLine(
                $"Invalid JSON format: {ex.Message}");

            return false;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(
                "JSON processing was cancelled.");

            return false;
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine(
                $"File not found: {ex.Message}");

            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine(
                $"Access denied: {ex.Message}");

            return false;
        }
        catch (IOException ex)
        {
            Console.WriteLine(
                $"File operation failed: {ex.Message}");

            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unexpected processing error: {ex.Message}");

            return false;
        }
        finally
        {
            // Remove temporary staging files.
            if (stagingDirectory is not null &&
                Directory.Exists(stagingDirectory))
            {
                try
                {
                    Directory.Delete(
                        stagingDirectory,
                        recursive: true);
                }
                catch (IOException)
                {
                    Console.WriteLine(
                        "Warning: Unable to remove temporary staging directory.");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine(
                        "Warning: Access denied while removing staging directory.");
                }
            }
        }
    }

    private bool ValidateFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Console.WriteLine("File path cannot be empty.");
            return false;
        }

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Vendor JSON file does not exist.");
            return false;
        }

        if (!Path.GetExtension(filePath).Equals(
            ".json",
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Only JSON files are supported.");
            return false;
        }

        FileInfo fileInfo = new(filePath);

        if (fileInfo.Length == 0)
        {
            Console.WriteLine("Vendor JSON file is empty.");
            return false;
        }

        return true;
    }

    private string? ValidateTransaction(
        Transaction? transaction,
        HashSet<string> receivedTransactionIds)
    {
        if (transaction is null)
        {
            return "Transaction object is null.";
        }

        if (string.IsNullOrWhiteSpace(transaction.TransactionId))
        {
            return "Transaction ID is missing.";
        }

        if (string.IsNullOrWhiteSpace(transaction.VendorName))
        {
            return "Vendor name is missing.";
        }

        if (transaction.Amount is null)
        {
            return "Transaction amount is missing.";
        }

        if (transaction.Amount <= 0)
        {
            return "Transaction amount must be a positive value.";
        }

        // Check for duplicate transaction IDs.
        if (!receivedTransactionIds.Add(transaction.TransactionId))
        {
            return "Duplicate transaction ID.";
        }

        return null;
    }

    private RejectedTransaction CreateRejectedTransaction(
        Transaction? transaction,
        string rejectionReason)
    {
        return new RejectedTransaction
        {
            TransactionId = transaction?.TransactionId,
            VendorName = transaction?.VendorName,
            Amount = transaction?.Amount,
            RejectionReason = rejectionReason
        };
    }

    private async Task WriteJsonFileAsync<T>(
        string filePath,
        T data,
        CancellationToken cancellationToken)
    {
        await using FileStream stream = new(
            filePath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 4096,
            useAsync: true);

        await JsonSerializer.SerializeAsync(
            stream,
            data,
            jsonOptions,
            cancellationToken);
    }

    private ProcessingSummary GenerateProcessingSummary(
        List<Transaction> validTransactions,
        List<RejectedTransaction> rejectedTransactions)
    {
        return new ProcessingSummary
        {
            TotalValidTransactions = validTransactions.Count,

            TotalRejectedTransactions = rejectedTransactions.Count,

            TotalValidTransactionAmount = validTransactions.Sum(
                transaction => transaction.Amount ?? 0),

            VendorWiseTotals = validTransactions
                .GroupBy(
                    transaction => transaction.VendorName!,
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => new VendorTransactionTotal
                {
                    VendorName = group.First().VendorName,

                    TransactionCount = group.Count(),

                    TotalTransactionAmount = group.Sum(
                        transaction => transaction.Amount ?? 0)
                })
                .OrderBy(vendor => vendor.VendorName)
                .ToList()
        };
    }
}