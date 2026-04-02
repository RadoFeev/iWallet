using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize]
[Route("api/wallets")]
public class WalletsController(WalletService walletService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) => Ok(await walletService.GetWalletsAsync(GetUserId(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateWalletRequest request, CancellationToken cancellationToken) => Ok(await walletService.CreateWalletAsync(GetUserId(), request, cancellationToken));

    [HttpGet("{walletId:guid}")]
    public async Task<IActionResult> Get(Guid walletId, CancellationToken cancellationToken) => Ok(await walletService.GetWalletAsync(walletId, cancellationToken));

    [HttpGet("{walletId:guid}/summary")]
    public async Task<IActionResult> Summary(Guid walletId, CancellationToken cancellationToken) => Ok(await walletService.GetActivitySummaryAsync(walletId, cancellationToken));

    [Authorize(Roles = "Admin,Support")]
    [HttpPost("{walletId:guid}/freeze")]
    public async Task<IActionResult> Freeze(Guid walletId, CancellationToken cancellationToken) => Ok(await walletService.FreezeWalletAsync(walletId, cancellationToken));

    [Authorize(Roles = "Admin,Support")]
    [HttpPost("{walletId:guid}/unfreeze")]
    public async Task<IActionResult> Unfreeze(Guid walletId, CancellationToken cancellationToken) => Ok(await walletService.UnfreezeWalletAsync(walletId, cancellationToken));

    [HttpGet("{walletId:guid}/beneficiaries")]
    public async Task<IActionResult> Beneficiaries(Guid walletId, CancellationToken cancellationToken) => Ok(await walletService.GetBeneficiariesAsync(walletId, cancellationToken));

    [HttpPost("{walletId:guid}/beneficiaries")]
    public async Task<IActionResult> AddBeneficiary(Guid walletId, BeneficiaryRequest request, CancellationToken cancellationToken) => Ok(await walletService.AddBeneficiaryAsync(walletId, request, cancellationToken));

    [HttpDelete("beneficiaries/{beneficiaryId:guid}")]
    public async Task<IActionResult> RemoveBeneficiary(Guid beneficiaryId, CancellationToken cancellationToken) => Ok(await walletService.RemoveBeneficiaryAsync(beneficiaryId, cancellationToken));
}
