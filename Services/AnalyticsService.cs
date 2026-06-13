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
    .GroupBy(t => new { t.CategoryId, CategoryName = t.Category!.Name })
    .Select(g => new
    {
        CategoryName = g.Key.CategoryName ?? "Uncategorized",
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

    public async Task<List<MonthlySpendingDto>> GetMonthlySummaryAsync(int userId)
    {
        var result = await _appDbContext.Transactions
        .Where(t => t.UserId == userId)      // filter by userId
        .GroupBy(t => new {t.Date.Year,t.Date.Month})    // group by year and month
        .Select(g => new MonthlySpendingDto
        {
            Year = g.Key.Year,
            Month = g.Key.Month,
            TotalIncome = g.Where(t => t.TransactionType == TransactionType.Income).Sum(t => t.Amount),
            TotalExpenses = g.Where(t => t.TransactionType == TransactionType.Expense).Sum(t => t.Amount),
            Balance = g.Where(t => t.TransactionType == TransactionType.Income).Sum(t => t.Amount) -
                    g.Where(t => t.TransactionType == TransactionType.Expense).Sum(t => t.Amount)
        })   // return MonthlySpendingDto shape
        .OrderByDescending(g => g.Year).ThenByDescending(g => g.Month)
                .ToListAsync();
    
        return result;   
    }

    public async Task<List<BudgetVsActualDto>> GetBudgetVsActualAsync(int userId, int month, int year)
{
    var budgets = await _appDbContext.Budgets
        .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
        .ToListAsync();

    var result = new List<BudgetVsActualDto>();

    foreach (var budget in budgets)
    {
        var actual = await _appDbContext.Transactions
            .Where(t => t.UserId == userId
                && t.CategoryId == budget.CategoryId
                && t.Date.Month == month
                && t.Date.Year == year
                && t.TransactionType == TransactionType.Expense)
            .SumAsync(t => t.Amount);

        result.Add(new BudgetVsActualDto
        {
            CategoryId = budget.CategoryId,
            BudgetAmount = budget.Amount,
            ActualSpending = actual,
            Remaining = budget.Amount - actual,
            IsOverBudget = actual > budget.Amount
        });
    }
    return result;
}
}
