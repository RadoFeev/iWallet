using FintechWallet.Application.DTOs;
using FintechWallet.Domain.Entities;

namespace FintechWallet.Application.Abstractions;

public interface ITokenService
{
    AuthResponse CreateTokens(UserAccount user);
}

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
}
