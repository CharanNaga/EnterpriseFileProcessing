namespace EFPRP.AsyncProgramming;
public class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("====================================");
        Console.WriteLine(" EFPRP ASYNCHRONOUS PROCESSING DEMO");
        Console.WriteLine("====================================");

        Console.WriteLine("\n--- 1. BASIC ASYNC/AWAIT ---");
        await ProcessTransactionAsync("TXN1001");

        Console.WriteLine("\n--- 2. TASK.WHENALL ---");
        await DemonstrateWhenAllAsync();

        Console.WriteLine("\n--- 3. TASK.WHENANY ---");
        await DemonstrateWhenAnyAsync();

        Console.WriteLine("\n--- 4. EXCEPTION HANDLING ---");
        await DemonstrateExceptionHandlingAsync();

        Console.WriteLine("\n--- 5. CANCELLATION ---");
        await DemonstrateCancellationAsync();

        Console.WriteLine("\n----6. Validate Transaction Async---");
        string validationResult = await ValidateTransactionAsync("TXN1002");
        Console.WriteLine(validationResult);

        Console.WriteLine("\n---7. Get Transaction Amount Async---");
        //decimal? amount = await GetTransactionAmountAsync("TXN005"); //Displays Transaction ID not found message.
        decimal? amount = await GetTransactionAmountAsync("TXN002");
        if(amount.HasValue)
        {
            Console.WriteLine($"Transaction amount: {amount.Value}");
        }
        else
        {
            Console.WriteLine("Transaction ID not found.");
        }

        Console.WriteLine("\n---8. Invalid Operation Exception Handling---");
        await DemonstrateInvalidOperationExcepionHandlingAsync();

        Console.WriteLine("\n---9. Cancellation with Transaction Processing---");
        await ProcessTransactionsWithCancellationAsync();
    }

    static async Task ProcessTransactionAsync(string transactionId)
    {
        Console.WriteLine($"Processing {transactionId}...");
        await Task.Delay(1000);
        Console.WriteLine($"{transactionId} processed successfully.");
    }

    static async Task DemonstrateWhenAllAsync()
    {
        Task<string> detailsTask = GetVendorDetailsAsync();
        Task<int> transactionCountTask = GetTransactionCountAsync();
        Task<bool> statusTask = GetVendorAccountStatusAsync();

        await Task.WhenAll(detailsTask, transactionCountTask, statusTask);

        Console.WriteLine(await detailsTask);
        Console.WriteLine($"Transaction count: {await transactionCountTask}");
        Console.WriteLine($"Vendor account active: {await statusTask}");
    }

    static async Task<string> GetVendorDetailsAsync()
    {
        await Task.Delay(2000);
        return "Vendor details retrieved successfully.";
    }

    static async Task<bool> GetVendorAccountStatusAsync()
    {
        await Task.Delay(1000);
        return true;
    }

    static async Task<int> GetTransactionCountAsync()
    {
        await Task.Delay(1500);
        return 42; // Simulated transaction count
    }

    static async Task DemonstrateWhenAnyAsync()
    {
        Task<string> service1 = CheckVendorServiceAsync("Vendor Service 1", 3000);
        Task<string> service2 = CheckVendorServiceAsync("Vendor Service 2", 1000);
        Task<string> service3 = CheckVendorServiceAsync("Vendor Service 3", 500);

        Task<string> first = await Task.WhenAny(service1, service2, service3);
        Console.WriteLine($"First response: {await first}");

        // Wait for and observe both tasks before leaving this demonstration.
        await Task.WhenAll(service1, service2, service3);
    }

    static async Task<string> CheckVendorServiceAsync(string serviceName, int delayMs)
    {
        await Task.Delay(delayMs);
        return $"{serviceName} responded.";
    }

    static async Task DemonstrateExceptionHandlingAsync()
    {
        try
        {
            await RetrieveVendorDataAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Vendor retrieval failed: {ex.Message}");
        }
    }

    static async Task RetrieveVendorDataAsync()
    {
        await Task.Delay(500);
        throw new InvalidOperationException(
            "Vendor information service is unavailable.");
    }
    static async Task DemonstrateCancellationAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(7500));

        try
        {
            await ProcessVendorTransactionsAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Vendor file processing was cancelled.");
        }
    }

    static async Task ProcessVendorTransactionsAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();

            Console.WriteLine($"Processing vendor transaction {i}...");
            await Task.Delay(1000, token);
        }
    }

    static async Task<string> ValidateTransactionAsync(string transactionId)
    {
        await Task.Delay(2000); // Simulate validation delay)
        return $"Transaction {transactionId} validated successfully.";
    }

    static async Task<decimal?> GetTransactionAmountAsync(string transactionId)
    {
        await Task.Delay(1500); // Simulate db delay

        //simulating database lookup
        Dictionary<string, decimal> transactions = new()
        {
            { "TXN001", 1500.50m },
            { "TXN002", 2500.75m },
            { "TXN003", 999.99m }
        };
        if (transactions.TryGetValue(transactionId, out decimal amount))
        {
            return amount;
        }

        return null; // Return null if transaction ID not found
    }

    static async Task DemonstrateInvalidOperationExcepionHandlingAsync()
    {
        try
        {
            await RetrieveTransactionDataAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Transaction retrieval failed: {ex.Message}");
        }
    }

    static async Task RetrieveTransactionDataAsync()
    {
        await Task.Delay(500);
        throw new InvalidOperationException(
            "Transaction processing service is unavailable.");
    }

    //Process ten transaction IDs with a one-second delay per item. Cancel after approximately three seconds using CancellationTokenSource. Catch OperationCanceledException and report how many items started.
    static async Task ProcessTransactionsWithCancellationAsync()
    {
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromSeconds(3));
        int itemsStarted = 0;
        try
        {
            await ProcessTransactionIdsAsync(cts.Token, () => itemsStarted++);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Transaction processing was cancelled.");
        }
        finally
        {
            Console.WriteLine($"Total items started: {itemsStarted}");
        }
    }

    static async Task ProcessTransactionIdsAsync(CancellationToken token, Action onItemStarted)
    {
        for (int i = 1; i <= 10; i++)
        {
            token.ThrowIfCancellationRequested();
            onItemStarted();
            Console.WriteLine($"Processing transaction ID {i}...");
            await Task.Delay(1000, token);
        }
    }
}