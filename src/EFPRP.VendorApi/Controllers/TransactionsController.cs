using EFPRP.VendorApi.Models;
using EFPRP.VendorApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFPRP.VendorApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(
        ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    // GET: api/transactions
    [HttpGet]
    public IActionResult GetTransactions()
    {
        IReadOnlyList<Transaction> transactions =
            _transactionService.GetAllTransactions();

        return Ok(transactions);
    }

    // GET: api/transactions/{transactionId}
    [HttpGet("{transactionId}")]
    public IActionResult GetTransactionById(string transactionId)
    {
        Transaction? transaction =
            _transactionService.GetTransactionById(transactionId);

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        return Ok(transaction);
    }

    //GET: /api/transactions/highest-value
    [HttpGet("highest-value")]
    public IActionResult GetHighestValueTransaction()
    {
        Transaction? transaction =
            _transactionService.GetHighestValueTransaction();

        if (transaction is null)
        {
            return NotFound("No transactions found.");
        }

        return Ok(transaction);
    }

    //GET: /api/transactions/vendor-totals
    [HttpGet("vendor-totals")]
    public IActionResult GetVendorWiseTotals()
    {
        IReadOnlyDictionary<string, decimal> vendorTotals =
            _transactionService.GetVendorWiseTotals();

        return Ok(vendorTotals);
    }

    // POST: api/transactions
    [HttpPost]
    public IActionResult CreateTransaction(
        CreateTransactionRequest request)
    {
        Transaction? transaction =
            _transactionService.CreateTransaction(request);

        if (transaction is null)
        {
            return Conflict(
                $"Transaction ID {request.TransactionId} already exists.");
        }

        return CreatedAtAction(
            nameof(GetTransactionById),
            new { transactionId = transaction.TransactionId },
            transaction);
    }

    // PUT: api/transactions/{transactionId}
    [HttpPut("{transactionId}")]
    public IActionResult UpdateTransaction(
        string transactionId,
        UpdateTransactionRequest request)
    {
        Transaction? transaction =
            _transactionService.UpdateTransaction(
                transactionId,
                request);

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        return Ok(transaction);
    }

    // PATCH: api/transactions/{transactionId}
    [HttpPatch("{transactionId}")]
    public IActionResult PartiallyUpdateTransaction(
        string transactionId,
        UpdateTransactionAmountRequest request)
    {
        Transaction? transaction =
            _transactionService.UpdateTransactionAmount(
                transactionId,
                request);

        if (transaction is null)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        return Ok(transaction);
    }

    // DELETE: api/transactions/{transactionId}
    [HttpDelete("{transactionId}")]
    public IActionResult DeleteTransaction(string transactionId)
    {
        bool isDeleted =
            _transactionService.DeleteTransaction(transactionId);

        if (!isDeleted)
        {
            return NotFound(
                $"Transaction {transactionId} was not found.");
        }

        return NoContent();
    }
}