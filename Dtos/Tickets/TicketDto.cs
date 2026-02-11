namespace ASPNETCoreWebAPI_CQRS.Dtos.Tickets;

public record TicketDto(Guid Id, string Title, string Description, DateTime CreatedAt);