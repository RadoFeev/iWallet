using FintechWallet.Domain.Enums;

namespace FintechWallet.Application.DTOs;

public record CreateSupportTicketRequest(string Subject, string Description, SupportTicketPriority Priority);
public record AddSupportTicketNoteRequest(string Body, bool IsInternal);
public record UpdateSupportTicketStatusRequest(SupportTicketStatus Status, Guid? AssignedToUserId);
public record SupportTicketDto(Guid Id, string Subject, string Description, SupportTicketStatus Status, SupportTicketPriority Priority, Guid UserAccountId, Guid? AssignedToUserId, DateTime CreatedUtc);
public record SupportTicketNoteDto(Guid Id, Guid UserAccountId, string Body, bool IsInternal, DateTime CreatedUtc);
