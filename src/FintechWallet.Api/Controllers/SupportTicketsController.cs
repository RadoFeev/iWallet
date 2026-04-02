using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize]
[Route("api/support-tickets")]
public class SupportTicketsController(SupportTicketService supportTicketService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) => Ok(await supportTicketService.ListAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateSupportTicketRequest request, CancellationToken cancellationToken) => Ok(await supportTicketService.CreateAsync(GetUserId(), request, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken) => Ok(await supportTicketService.GetAsync(id, cancellationToken));

    [HttpGet("{id:guid}/notes")]
    public async Task<IActionResult> Notes(Guid id, CancellationToken cancellationToken) => Ok(await supportTicketService.GetNotesAsync(id, cancellationToken));

    [HttpPost("{id:guid}/notes")]
    public async Task<IActionResult> AddNote(Guid id, AddSupportTicketNoteRequest request, CancellationToken cancellationToken) => Ok(await supportTicketService.AddNoteAsync(id, GetUserId(), request, cancellationToken));

    [Authorize(Roles = "Admin,Support")]
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateSupportTicketStatusRequest request, CancellationToken cancellationToken) => Ok(await supportTicketService.UpdateStatusAsync(id, request, cancellationToken));
}
