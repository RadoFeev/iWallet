using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Route("api/system")]
public class SystemController : ApiControllerBase
{
    [AllowAnonymous]
    [HttpGet("status")]
    public IActionResult Status() => Ok(new { status = "ok", utcNow = DateTime.UtcNow, service = "Fintech Wallet Platform" });

    [Authorize(Roles = "Admin")]
    [HttpGet("config")]
    public IActionResult Config() => Ok(new { environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development" });

    [Authorize(Roles = "Admin")]
    [HttpGet("version")]
    public IActionResult Version() => Ok(new { version = "0.1.0", build = "starter-enterprise" });
}
