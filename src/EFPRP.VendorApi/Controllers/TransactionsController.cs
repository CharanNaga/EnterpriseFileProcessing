using EFPRP.VendorApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EFPRP.VendorApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private static readonly List<Transaction> transactions = new()
    {
        new Transaction
        {
            TransactionId = "TXN5001",
            VendorName = "ABC",
            Amount = 5000,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        },
        new Transaction
        {
            TransactionId = "TXN5002",
            VendorName = "XYZ",
            Amount = 7500,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        }
    };

    // GET: api/transactions
    [HttpGet]
    public IActionResult GetTransactions()
    {
        return Ok(transactions);
    }

    // GET: api/transactions/TXN5001
    [HttpGet("{transactionId}")]
    public IActionResult GetTransactionById(string transactionId)
    {
        Transaction? transaction = transactions.FirstOrDefault(
            t => string.Equals(
                t.TransactionId,
                transactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        return Ok(transaction);
    }

    // POST: api/transactions
    [HttpPost]
    public IActionResult CreateTransaction(
        CreateTransactionRequest request)
    {
        bool transactionExists = transactions.Any(
            t => string.Equals(
                t.TransactionId,
                request.TransactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transactionExists)
        {
            return Conflict(
                $"Transaction ID {request.TransactionId} already exists.");
        }

        Transaction transaction = new()
        {
            TransactionId = request.TransactionId,
            VendorName = request.VendorName,
            Amount = request.Amount,
            Status = "Accepted",
            CreatedAtUtc = DateTime.UtcNow
        };

        transactions.Add(transaction);

        return CreatedAtAction(
            nameof(GetTransactionById),
            new { transactionId = transaction.TransactionId },
            transaction);
    }

    //PUT: api/transactions/{transactionId}
    [HttpPut("{transactionId}")]
    public IActionResult UpdateTransaction(
        string transactionId,
        UpdateTransactionRequest request)
    {
        Transaction? transaction = transactions.FirstOrDefault(
            t => string.Equals(
                t.TransactionId,
                transactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }
        transaction.VendorName = request.VendorName;
        transaction.Amount = request.Amount;
        return Ok(transaction);
    }

    //PATCH: /api/transactions/{transactionId}
    [HttpPatch("{transactionId}")]
    public IActionResult PartiallyUpdateTransaction(
        string transactionId,
        UpdateTransactionAmountRequest request)
    {
        Transaction? transaction = transactions.FirstOrDefault(
            t => string.Equals(
                t.TransactionId,
                transactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        transaction.Amount = request.Amount;
        return Ok(transaction);
    }

    // DELETE: api/transactions/TXN5001
    [HttpDelete("{transactionId}")]
    public IActionResult DeleteTransaction(string transactionId)
    {
        Transaction? transaction = transactions.FirstOrDefault(
            t => string.Equals(
                t.TransactionId,
                transactionId,
                StringComparison.OrdinalIgnoreCase));

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        transactions.Remove(transaction);

        return NoContent();
    }
}