namespace ASPNETCoreWebAPI_CQRS.Dtos.Tickets;

public record UpsertTicketDto(Guid Id, string Title, string Description, DateTime CreatedAt);
