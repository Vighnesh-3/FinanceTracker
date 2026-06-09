using financeTracker.Api.Data;
using financeTracker.Api.Dtos;
using financeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Api.Services;


public class AnalyticsService 
{
    private readonly AppDbContext _appDbContext;
    public AnalyticsService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }
    public async Task<SpendingSummaryDto> GetSpendingSummaryAsync(int userId)
    {
        var totalIncome = await _appDbContext.Transactions.Where(t => t.UserId == userId && t.TransactionType == TransactionType.Income).SumAsync(t => t.Amount);
        var totalExpenses = await _appDbContext.Transactions.Where(t=> t.UserId == userId && t.TransactionType == TransactionType.Expense).SumAsync(t => t.Amount);
        var spendingByCategory = await _appDbContext.Transactions
    .Where(t => t.UserId == userId)
    .GroupBy(t => new { t.CategoryId, t.Category.Name })
    .Select(g => new
    {
        CategoryName = g.Key.Name,
        Total = g.Sum(t => t.Amount)
    })
    .ToListAsync();
        return new SpendingSummaryDto
        {
            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,
            Balance = totalIncome - totalExpenses,
            SpendingByCategory = spendingByCategory.Select(s => new CategorySpendingDto
            {
                Category = s.CategoryName.ToString(),
                Total = s.Total
            }).ToList()
        };
    }
}
