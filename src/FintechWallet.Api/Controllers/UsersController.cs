using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize]
[Route("api/users")]
public class UsersController(AuthService authService) : ApiControllerBase
{
    [HttpGet("me")]
    public IActionResult Me() => Ok(new { userId = GetUserId(), roles = User.Claims.Where(x => x.Type.EndsWith("role", StringComparison.OrdinalIgnoreCase)).Select(x => x.Value).ToArray() });

    [Authorize(Roles = "Admin")]
    [HttpPost("roles")]
    public async Task<IActionResult> AssignRole(AssignRoleRequest request, CancellationToken cancellationToken) => Ok(await authService.AssignRoleAsync(request, cancellationToken));

    [Authorize(Roles = "Admin,Support")]
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string q) => Ok(new { query = q, message = "Search endpoint scaffolded for admin/support console." });
}
