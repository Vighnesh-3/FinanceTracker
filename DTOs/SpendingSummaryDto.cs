namespace financeTracker.Api.Dtos;
public class SpendingSummaryDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal Balance { get; set; }
    public List<CategorySpendingDto> SpendingByCategory { get; set; } = new();
}
public class CategorySpendingDto
{
    public string Category { get; set; } = string.Empty;
    public decimal Total { get; set; }
}