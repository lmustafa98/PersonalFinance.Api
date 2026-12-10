using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models;

namespace PersonalFinance.Api.DTOs.Transactions;

public class CreateTransactionRequestDto
{
    [Required]
    public DateTime Date { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    public TransactionType Type { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}