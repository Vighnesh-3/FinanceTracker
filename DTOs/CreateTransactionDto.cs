using System.ComponentModel.DataAnnotations;
using financeTracker.Api.Models;

namespace financeTracker.Api.Dtos;

public class CreateTransactionDto
{
    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(0,int.MaxValue,MinimumIsExclusive = true,ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Required]
    public TransactionType TransactionType { get; set; }

    [Required]
    public DateOnly Date { get; set; }
    [Required]
    public int CategoryId { get; set; }
}