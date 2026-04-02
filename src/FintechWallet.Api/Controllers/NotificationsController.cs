using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize]
[Route("api/notifications")]
public class NotificationsController(NotificationService notificationService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) => Ok(await notificationService.GetForUserAsync(GetUserId(), cancellationToken));

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken cancellationToken) => Ok(await notificationService.MarkReadAsync(id, cancellationToken));
}
