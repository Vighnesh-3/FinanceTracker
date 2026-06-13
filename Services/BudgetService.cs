using financeTracker.Api.Data;
using financeTracker.Api.Dtos;
using financeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Api.Services;

public class BudgetService
{
    private readonly AppDbContext _appDbContext;
    public BudgetService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<BudgetDto> CreateAsync(CreateBudgetDto dto, int userId)
    {
        var budget = new Budget
        {
            UserId = userId,
            CategoryId = dto.CategoryId,
            Amount = dto.Amount,
            Month = dto.Month,
            Year = dto.Year
        };
        await _appDbContext.Budgets.AddAsync(budget);
        await _appDbContext.SaveChangesAsync();
        return new BudgetDto
        {
            Id = budget.Id,
            CategoryId = budget.CategoryId,
            Amount = budget.Amount,
            Month = budget.Month,
            Year = budget.Year
        };
    }

    public async Task<List<BudgetDto>> GetAllAsync(int userId)
    {
        return await _appDbContext.Budgets
            .Where(b => b.UserId == userId)
            .Select(b => new BudgetDto
            {
                Id = b.Id,
                CategoryId = b.CategoryId,
                Amount = b.Amount,
                Month = b.Month,
                Year = b.Year
            })
            .ToListAsync();
    }
}