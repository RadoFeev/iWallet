using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize(Roles = "Admin,Support")]
[Route("api/admin")]
public class AdminController(AdminService adminService) : ApiControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) => Ok(await adminService.GetDashboardAsync(cancellationToken));

    [HttpGet("fraud-reviews")]
    public async Task<IActionResult> FraudReviews(CancellationToken cancellationToken) => Ok(await adminService.GetFraudQueueAsync(cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpPost("fraud-reviews/decision")]
    public async Task<IActionResult> DecideFraud(FraudReviewDecisionRequest request, CancellationToken cancellationToken) => Ok(await adminService.DecideFraudReviewAsync(GetUserId(), request, cancellationToken));

    [HttpGet("audit-logs")]
    public async Task<IActionResult> AuditLogs(CancellationToken cancellationToken) => Ok(await adminService.GetAuditLogsAsync(cancellationToken));

    [HttpGet("feature-flags")]
    public async Task<IActionResult> FeatureFlags(CancellationToken cancellationToken) => Ok(await adminService.GetFeatureFlagsAsync(cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpPut("feature-flags/{id:guid}")]
    public async Task<IActionResult> UpdateFeatureFlag(Guid id, UpdateFeatureFlagRequest request, CancellationToken cancellationToken) => Ok(await adminService.UpdateFeatureFlagAsync(id, request, cancellationToken));

    [HttpGet("analytics")]
    public IActionResult Analytics() => Ok(new { message = "Operational analytics endpoint scaffolded for admin console." });

    [HttpGet("users")]
    public IActionResult Users([FromQuery] string? search) => Ok(new { search, message = "Admin user search endpoint scaffolded." });

    [HttpGet("wallets")]
    public IActionResult Wallets([FromQuery] string? search) => Ok(new { search, message = "Admin wallet search endpoint scaffolded." });
}
