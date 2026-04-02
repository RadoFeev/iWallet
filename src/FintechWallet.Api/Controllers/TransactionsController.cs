using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FintechWallet.Api.Controllers;

[Authorize]
[Route("api/transactions")]
[EnableRateLimiting("transactions")]
public class TransactionsController(TransactionService transactionService) : ApiControllerBase
{
    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit(DepositRequest request, CancellationToken cancellationToken) => Ok(await transactionService.DepositAsync(GetUserId(), request, cancellationToken));

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw(WithdrawRequest request, CancellationToken cancellationToken) => Ok(await transactionService.WithdrawAsync(GetUserId(), request, cancellationToken));

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(TransferRequest request, CancellationToken cancellationToken) => Ok(await transactionService.TransferAsync(GetUserId(), request, cancellationToken));

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] TransactionQuery query, CancellationToken cancellationToken) => Ok(await transactionService.SearchAsync(query, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken) => Ok(await transactionService.GetTransactionAsync(id, cancellationToken));
}
