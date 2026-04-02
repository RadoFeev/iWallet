using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected Guid GetUserId()
    {
        var value = User.FindFirstValue("user_id") ?? User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(ClaimTypes.Name);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
