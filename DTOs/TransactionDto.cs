using financeTracker.Api.Models;

namespace financeTracker.Api.Dtos;

public class TransactionDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public DateOnly Date { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
}