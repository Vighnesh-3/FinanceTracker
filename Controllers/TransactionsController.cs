using System.Security.Claims;
using financeTracker.Api.Dtos;
using financeTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace financeTracker.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactionService;
    public TransactionsController(TransactionService transactionService)
    {
        _transactionService = transactionService;  
    }

    [HttpPost]
    public async Task<IActionResult> CreateTrxAsync([FromBody] CreateTransactionDto createTransactionDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _transactionService.CreateAsync(createTransactionDto,userId);
        return Ok(result);   
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTransactions()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _transactionService.GetAllAsync(userId);
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _transactionService.GetByIdAsync(id,userId);
        return Ok(result);   
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransactionById(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        await _transactionService.DeleteAsync(id, userId);
        return NoContent(); 
    }

}