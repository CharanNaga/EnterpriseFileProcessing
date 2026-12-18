
using System.Globalization;
using EFPRP.FileHandling.Services;

namespace EFPRP.FileHandling;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(" ENTERPRISE FILE PROCESSING PLATFORM");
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

        // Demonstrate file and directory operations.
        DemonstrateFileOperations(inputDirectory);
        DemonstrateDirectoryOperations(inputDirectory);

        // Create sample vendor file if it does not already exist.
        string vendorFilePath = Path.Combine(
            inputDirectory,
            "VendorTransactions.csv");

        CreateSampleVendorFile(vendorFilePath);

        Console.WriteLine();
        Console.WriteLine("Starting vendor file processing...");

        FileHandlingService fileHandlingService = new();

        using CancellationTokenSource cts = new();

        // Cancel processing if it exceeds 15 seconds.
        cts.CancelAfter(TimeSpan.FromSeconds(15));

        bool isProcessed = await fileHandlingService.ProcessVendorFileAsync(
            vendorFilePath,
            cts.Token);

        if (isProcessed)
        {
            ArchiveProcessedVendorFile(
                vendorFilePath,
                processedArchiveDirectory);

            Console.WriteLine();
            Console.WriteLine("Vendor file archived successfully.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(
                "Vendor file was not archived because processing did not complete successfully.");
        }

        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine(" APPLICATION EXECUTION COMPLETED");
        Console.WriteLine("========================================");
    }

    private static void DemonstrateFileOperations(string directoryPath)
    {
        Console.WriteLine();
        Console.WriteLine("========== FILE OPERATIONS ==========");

        string sampleFilePath = Path.Combine(
            directoryPath,
            "FileOperationsDemo.txt");

        File.WriteAllText(
            sampleFilePath,
            "This file demonstrates basic C# file operations.");

        Console.WriteLine($"File created: {sampleFilePath}");

        string content = File.ReadAllText(sampleFilePath);

        Console.WriteLine($"File content: {content}");

        FileInfo fileInfo = new(sampleFilePath);

        Console.WriteLine($"File name: {fileInfo.Name}");
        Console.WriteLine($"File extension: {fileInfo.Extension}");
        Console.WriteLine($"File size: {fileInfo.Length} bytes");

        string renamedFilePath = Path.Combine(
            directoryPath,
            "FileOperationsDemo_Renamed.txt");

        File.Move(
            sampleFilePath,
            renamedFilePath,
            overwrite: true);

        Console.WriteLine($"File renamed to: {renamedFilePath}");
    }

    private static void DemonstrateDirectoryOperations(string directoryPath)
    {
        Console.WriteLine();
        Console.WriteLine("========== DIRECTORY OPERATIONS ==========");

        string demoDirectory = Path.Combine(
            directoryPath,
            "DirectoryDemo");

        Directory.CreateDirectory(demoDirectory);

        Console.WriteLine($"Directory created: {demoDirectory}");

        DirectoryInfo directoryInfo = new(demoDirectory);

        Console.WriteLine($"Directory name: {directoryInfo.Name}");
        Console.WriteLine($"Directory exists: {directoryInfo.Exists}");

        string[] files = Directory.GetFiles(directoryPath);

        Console.WriteLine($"Files in Input directory: {files.Length}");

        foreach (string file in files)
        {
            Console.WriteLine($"- {Path.GetFileName(file)}");
        }

        // Remove the demonstration directory if it is empty.
        if (!Directory.EnumerateFileSystemEntries(demoDirectory).Any())
        {
            Directory.Delete(demoDirectory);

            Console.WriteLine("Empty demonstration directory deleted.");
        }
    }

    private static void CreateSampleVendorFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            Console.WriteLine();
            Console.WriteLine(
                "Existing vendor CSV file found. Using the existing file.");

            return;
        }

        string[] sampleData =
        {
            "TransactionId,VendorName,Amount",
            "TXN1001,ABC,1500",
            "TXN1002,XYZ,2500",
            "TXN1003,PQR,3500",
            "TXN1004,ABC,4500",
            "TXN1005,XYZ,5000",
            "TXN1006,PQR,6500",
            "TXN1007,ABC,7500",
            "TXN1008,XYZ,8500",
            "TXN1001,ABC,9500"
        };

        File.WriteAllLines(filePath, sampleData);

        Console.WriteLine();
        Console.WriteLine($"Sample vendor file created: {filePath}");
    }

    private static void ArchiveProcessedVendorFile(
        string sourceFilePath,
        string archiveDirectory)
    {
        if (!File.Exists(sourceFilePath))
        {
            Console.WriteLine("Source vendor file no longer exists.");
            return;
        }

        Directory.CreateDirectory(archiveDirectory);

        string timestamp = DateTime.UtcNow.ToString(
            "yyyyMMdd_HHmmss_fff",
            CultureInfo.InvariantCulture);

        string archivedFileName =
            $"VendorTransactions_{timestamp}.csv";

        string destinationPath = Path.Combine(
            archiveDirectory,
            archivedFileName);

        File.Move(
            sourceFilePath,
            destinationPath);

        Console.WriteLine($"Archived vendor file: {destinationPath}");
    }
}
