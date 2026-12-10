using PersonalFinance.Api.Models;

namespace PersonalFinance.Api.DTOs.Transactions;

public class TransactionResponseDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public string? Notes { get; set; }
}