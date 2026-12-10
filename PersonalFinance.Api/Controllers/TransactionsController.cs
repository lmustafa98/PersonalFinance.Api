using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.DTOs.Transactions;
using PersonalFinance.Api.Models;

namespace PersonalFinance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public TransactionsController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTransactionRequestDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "User identity is missing." });
        }

        var transaction = new Transaction
        {
            Date = dto.Date,
            Amount = dto.Amount,
            Category = dto.Category.Trim(),
            Type = dto.Type,
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
            UserId = userId
        };

        _dbContext.Transactions.Add(transaction);
        await _dbContext.SaveChangesAsync();

        var response = new TransactionResponseDto
        {
            Id = transaction.Id,
            Date = transaction.Date,
            Amount = transaction.Amount,
            Category = transaction.Category,
            Type = transaction.Type,
            Notes = transaction.Notes
        };

        return CreatedAtAction(nameof(GetMine), new { id = transaction.Id }, response);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<IEnumerable<TransactionResponseDto>>> GetMine()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "User identity is missing." });
        }

        // Enforce ownership in the query using the authenticated user's ID.
        var transactions = await _dbContext.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Select(t => new TransactionResponseDto
            {
                Id = t.Id,
                Date = t.Date,
                Amount = t.Amount,
                Category = t.Category,
                Type = t.Type,
                Notes = t.Notes
            })
            .ToListAsync();

        return Ok(transactions);
    }
}
