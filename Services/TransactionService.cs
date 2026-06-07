using financeTracker.Api.Data;
using financeTracker.Api.Dtos;
using financeTracker.Api.Exceptions;
using financeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Api.Services;

public class TransactionService
{
    private readonly AppDbContext _appDbContext;
    public TransactionService(AppDbContext appDbContext){
        _appDbContext = appDbContext;
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto createTransactionDto,int userId)
    {
        var transaction = new Transaction
        {
            UserId = userId,
            Description = createTransactionDto.Description,
            Amount = createTransactionDto.Amount,
            TransactionType = createTransactionDto.TransactionType,
            Date = createTransactionDto.Date,
            CategoryId = createTransactionDto.CategoryId,
            CreatedAt = DateTime.UtcNow 
        };
        await _appDbContext.Transactions.AddAsync(transaction);
        await _appDbContext.SaveChangesAsync();
        return new TransactionDto
        {
            Id = transaction.Id,
            Description = createTransactionDto.Description,
            Amount = createTransactionDto.Amount,
            TransactionType = createTransactionDto.TransactionType,
            Date = createTransactionDto.Date,
            CategoryId = createTransactionDto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public async Task<List<TransactionDto>> GetAllAsync(int userId)
    {
        var transactions = await _appDbContext.Transactions.Where(t => t.UserId == userId).ToListAsync();
        var transactionDtos = transactions.Select(t => new TransactionDto
        {
            Id = t.Id,
            Description = t.Description,
            Amount = t.Amount,
            TransactionType = t.TransactionType,
            Date = t.Date,
            CategoryId = t.CategoryId,
            CreatedAt = t.CreatedAt
        }).ToList();
        return transactionDtos;
    }

    public async Task<TransactionDto> GetByIdAsync(int id, int userId)
    {
        var transaction = await _appDbContext.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if(transaction == null) throw new AppException("No Transactions for the User ID",404);
        return new TransactionDto
        {
            Id = transaction.Id,
            Description = transaction.Description,
            Amount = transaction.Amount,
            TransactionType = transaction.TransactionType,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            CreatedAt = transaction.CreatedAt
        };
    }

    public async Task DeleteAsync(int id, int userId)
    {
        var transaction = await _appDbContext.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if(transaction == null) throw new AppException("No transaction found",404);
        _appDbContext.Transactions.Remove(transaction);
        await _appDbContext.SaveChangesAsync();       
    }
}