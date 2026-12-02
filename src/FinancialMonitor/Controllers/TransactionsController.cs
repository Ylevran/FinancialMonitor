using FinancialMonitor.DTOs;
using FinancialMonitor.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialMonitor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController(ITransactionProcessor processor) : ControllerBase
{
    private readonly ITransactionProcessor _processor = processor;

    [HttpPost("add")]
    public async Task<IActionResult> Add(AddTransactionRequest request)
    {
        try
        {
            var transaction = await _processor.ProcessTransactionAsync(request.Amount, request.Currency);
            return StatusCode(201, transaction);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}