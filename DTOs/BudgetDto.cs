using System.ComponentModel.DataAnnotations;

namespace financeTracker.Api.Dtos;

public class BudgetDto
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
    
    [Range(1, 12)]
    public int Month { get; set; }
    
    [Range(2000, 2100)]
    public int Year { get; set; }

}