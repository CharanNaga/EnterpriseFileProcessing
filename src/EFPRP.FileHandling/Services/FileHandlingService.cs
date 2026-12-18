
using System.Globalization;
using EFPRP.FileHandling.Models;

namespace EFPRP.FileHandling.Services;

public class FileHandlingService
{
    private const string ExpectedHeader = "TransactionId,VendorName,Amount";

    public async Task<bool> ProcessVendorFileAsync(
        string filePath,
        CancellationToken cancellationToken)
    {
        string? stagingDirectory = null;

        try
        {
            if (!await ValidateFileAsync(filePath, cancellationToken))
            {
                return false;
            }

            // Resolve the project root directory.
            string projectRootDirectory = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

            // Create the Output and Archive directories under the project root.
            string outputDirectory = Path.Combine(
                projectRootDirectory,
                "Output");

            string archiveDirectory = Path.Combine(
                outputDirectory,
                "Archive");

            Directory.CreateDirectory(outputDirectory);
            Directory.CreateDirectory(archiveDirectory);

            string executionId = DateTime.UtcNow.ToString(
                "yyyyMMdd_HHmmss_fff",
                CultureInfo.InvariantCulture);

            // Generate reports in a temporary directory first.
            stagingDirectory = Path.Combine(
                outputDirectory,
                $".staging_{executionId}");

            Directory.CreateDirectory(stagingDirectory);

            List<Transaction> validTransactions = new();
            List<string> rejectedTransactions = new();

            HashSet<string> receivedTransactionIds = new(
                StringComparer.OrdinalIgnoreCase);

            await ReadAndValidateTransactionsAsync(
                filePath,
                validTransactions,
                rejectedTransactions,
                receivedTransactionIds,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            // Prepare valid transaction report.
            List<string> validReport = new()
            {
                "TransactionId,VendorName,Amount"
            };

            validReport.AddRange(
                validTransactions.Select(transaction =>
                    $"{transaction.TransactionId},{transaction.VendorName},{transaction.Amount.ToString(CultureInfo.InvariantCulture)}"));

            // Prepare rejected transaction report.
            List<string> rejectedReport = new()
            {
                "TransactionId,VendorName,Amount,RejectionReason"
            };

            rejectedReport.AddRange(rejectedTransactions);

            string stagedValidReport = Path.Combine(
                stagingDirectory,
                "ValidTransactions.txt");

            string stagedRejectedReport = Path.Combine(
                stagingDirectory,
                "RejectedTransactions.txt");

            // Write both reports into the staging directory.
            await File.WriteAllLinesAsync(
                stagedValidReport,
                validReport,
                cancellationToken);

            await File.WriteAllLinesAsync(
                stagedRejectedReport,
                rejectedReport,
                cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            // Define final report paths.
            string finalValidReport = Path.Combine(
                outputDirectory,
                "ValidTransactions.txt");

            string finalRejectedReport = Path.Combine(
                outputDirectory,
                "RejectedTransactions.txt");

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
                            "ValidTransactions.txt"));
                }

                if (File.Exists(finalRejectedReport))
                {
                    File.Move(
                        finalRejectedReport,
                        Path.Combine(
                            previousReportsDirectory,
                            "RejectedTransactions.txt"));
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

            Console.WriteLine();
            Console.WriteLine("Vendor file processing completed.");
            Console.WriteLine($"Valid transactions: {validTransactions.Count}");
            Console.WriteLine($"Rejected transactions: {rejectedTransactions.Count}");
            Console.WriteLine($"Valid report: {finalValidReport}");
            Console.WriteLine($"Rejected report: {finalRejectedReport}");

            return true;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Vendor file processing was cancelled.");
            return false;
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"File not found: {ex.Message}");
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Access denied: {ex.Message}");
            return false;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"File operation failed: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected processing error: {ex.Message}");
            return false;
        }
        finally
        {
            // Remove temporary staging files after success, failure, or cancellation.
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
                        "Warning: Unable to remove the temporary staging directory.");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine(
                        "Warning: Access denied while removing the staging directory.");
                }
            }
        }
    }

    private async Task<bool> ValidateFileAsync(
        string filePath,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            Console.WriteLine("File path cannot be empty.");
            return false;
        }

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Vendor file does not exist.");
            return false;
        }

        if (!Path.GetExtension(filePath).Equals(
            ".csv",
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Only CSV files are supported.");
            return false;
        }

        FileInfo fileInfo = new(filePath);

        if (fileInfo.Length == 0)
        {
            Console.WriteLine("Vendor file is empty.");
            return false;
        }

        await using FileStream stream = new(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        using StreamReader reader = new(stream);

        string? header = await reader.ReadLineAsync(cancellationToken);

        if (!string.Equals(
            header?.Trim(),
            ExpectedHeader,
            StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Invalid CSV header.");
            return false;
        }

        return true;
    }

    private async Task ReadAndValidateTransactionsAsync(
        string filePath,
        List<Transaction> validTransactions,
        List<string> rejectedTransactions,
        HashSet<string> receivedTransactionIds,
        CancellationToken cancellationToken)
    {
        await using FileStream stream = new(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        using StreamReader reader = new(stream);

        // Skip the header because it was already validated.
        await reader.ReadLineAsync(cancellationToken);

        string? line;
        int lineNumber = 1;

        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            cancellationToken.ThrowIfCancellationRequested();

            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                rejectedTransactions.Add(
                    $",,,Line {lineNumber}: Empty row.");

                continue;
            }

            string[] columns = line.Split(',');

            if (columns.Length != 3)
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Expected exactly 3 columns.");

                continue;
            }

            string transactionId = columns[0].Trim();
            string vendorName = columns[1].Trim();
            string amountText = columns[2].Trim();

            if (string.IsNullOrWhiteSpace(transactionId))
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Transaction ID is missing.");

                continue;
            }

            if (string.IsNullOrWhiteSpace(vendorName))
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Vendor name is missing.");

                continue;
            }

            if (!decimal.TryParse(
                amountText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount))
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Invalid transaction amount.");

                continue;
            }

            if (amount <= 0)
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Amount must be greater than zero.");

                continue;
            }

            // Accept the first valid occurrence of an ID.
            // Reject subsequent occurrences, ignoring letter casing.
            if (!receivedTransactionIds.Add(transactionId))
            {
                rejectedTransactions.Add(
                    $"{line},Line {lineNumber}: Duplicate transaction ID.");

                continue;
            }

            Transaction transaction = new(
                transactionId,
                vendorName,
                amount);

            validTransactions.Add(transaction);
        }
    }
}