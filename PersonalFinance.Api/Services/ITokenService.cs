using PersonalFinance.Api.Models;

namespace PersonalFinance.Api.Services;

public interface ITokenService
{
    (string token, DateTime expiresAtUtc) CreateToken(ApplicationUser user);
}