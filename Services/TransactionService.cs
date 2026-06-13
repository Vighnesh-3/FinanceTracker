using financeTracker.Api.Data;
using financeTracker.Api.Dtos;
using financeTracker.Api.Exceptions;
using financeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Api.Services;

public class TransactionService
{
    private readonly AppDbContext _appDbContext;
    private readonly AiService _aiService;
    public TransactionService(AppDbContext appDbContext,AiService aiService){
        _appDbContext = appDbContext;
        _aiService = aiService;
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto createTransactionDto,int userId)
    {
        var categoryId = createTransactionDto.CategoryId;

        if (categoryId == null)
        {
            var suggestedCategory = await _aiService.CategorizeTransactionAsync(createTransactionDto.Description);
            
            var category = await _appDbContext.Categories
                .FirstOrDefaultAsync(c => c.Name == suggestedCategory);
            
            categoryId = category?.Id ?? 1;
        }
        var transaction = new Transaction
        {
            UserId = userId,
            Description = createTransactionDto.Description,
            Amount = createTransactionDto.Amount,
            TransactionType = createTransactionDto.TransactionType,
            Date = createTransactionDto.Date,
        CategoryId = categoryId!.Value,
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
            CategoryId = categoryId!.Value,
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