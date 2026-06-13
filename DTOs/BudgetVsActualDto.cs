namespace financeTracker.Api.Dtos;

public class BudgetVsActualDto
{
    public int CategoryId { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal ActualSpending { get; set; }
    public decimal Remaining { get; set; }
    public bool IsOverBudget { get; set; }
}