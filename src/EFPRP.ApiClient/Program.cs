using System.Net;
using System.Net.Http.Json;

namespace EFPRP.ApiClient;

public class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(" EFPRP API CLIENT");
        Console.WriteLine("========================================");

        using HttpClient httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7247")
        };

        try
        {
            //Setting CancellationTokenSource to cancel the request after 10 seconds.
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

            // GET: Retrieve all transactions.
            Console.WriteLine();
            Console.WriteLine("Retrieving all transactions...");

            cts.Token.ThrowIfCancellationRequested();
            List<TransactionResponse>? transactions =
                await httpClient.GetFromJsonAsync<List<TransactionResponse>>(
                    "/api/transactions", cts.Token);

            if (transactions is not null)
            {
                foreach (TransactionResponse transaction in transactions)
                {
                    Console.WriteLine(
                        $"{transaction.TransactionId} | " +
                        $"{transaction.VendorName} | " +
                        $"{transaction.Amount}");
                }
            }

            //GET: Retrieve a specific transaction by ID.
            Console.WriteLine();
            Console.WriteLine("Retrieving transaction TXN5001...");
            cts.Token.ThrowIfCancellationRequested();

            using HttpResponseMessage getResponse = await httpClient.GetAsync("/api/transactions/TXN5001",cts.Token);

            if (getResponse.IsSuccessStatusCode)
            {
                TransactionResponse? specificTransaction =
                    await getResponse.Content.ReadFromJsonAsync<TransactionResponse>(
                        cancellationToken: cts.Token);

                if (specificTransaction is not null)
                {
                    Console.WriteLine(
                        $"{specificTransaction.TransactionId} | " +
                        $"{specificTransaction.VendorName} | " +
                        $"{specificTransaction.Amount}");
                }
            }
            else if (getResponse.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine("Requested transaction was not found.");
            }
            else
            {
                Console.WriteLine(
                    $"GET failed: {(int)getResponse.StatusCode} " +
                    $"{getResponse.StatusCode}");
            }


            // POST: Submit a new transaction.
            Console.WriteLine();
            Console.WriteLine("Submitting a new transaction...");

            cts.Token.ThrowIfCancellationRequested();
            CreateTransactionRequest newTransaction = new()
            {
                TransactionId = "TXN6001",
                VendorName = "MNO",
                Amount = 8500
            };

            // Attempt to create the transaction object again with the same ID to test conflict handling.
            CreateTransactionRequest newTransaction1 = new()
            {
                TransactionId = "TXN6001",
                VendorName = "MNO",
                Amount = 15500
            };

            using HttpResponseMessage postResponse =
                await httpClient.PostAsJsonAsync(
                    "/api/transactions",
                    newTransaction,cts.Token);

            // Attempt to submit the transaction again with the same ID to test conflict handling.
            using HttpResponseMessage postResponse1 =
                await httpClient.PostAsJsonAsync(
                    "/api/transactions",
                    newTransaction1,cts.Token);

            // Display the response status code and message.
            await DisplayStatusAsync(postResponse);
            await DisplayStatusAsync(postResponse1);

        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine(
                $"HTTP communication error: {ex.Message}");
        }
        catch (TaskCanceledException ex)
        {
            Console.WriteLine(
                $"Request was cancelled or timed out: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("API Client execution completed.");
    }

    private static async Task DisplayStatusAsync(HttpResponseMessage response)
    {
        Console.WriteLine(
            $"POST Status: {(int)response.StatusCode} " +
            $"{response.StatusCode}");

        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Transaction submitted successfully.");
            string responseBody = await response.Content.ReadAsStringAsync();

            Console.WriteLine(responseBody);
        }

        else if (response.StatusCode == HttpStatusCode.Conflict)
        {
            Console.WriteLine("Transaction ID already exists.");
        }

        else
        {
            Console.WriteLine($"API Returned: {(int)response.StatusCode} {response.StatusCode}");
        }
    }
}

public class CreateTransactionRequest
{
    public string TransactionId { get; set; } = string.Empty;

    public string VendorName { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}

public class TransactionResponse
{
    public string TransactionId { get; set; } = string.Empty;

    public string VendorName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}