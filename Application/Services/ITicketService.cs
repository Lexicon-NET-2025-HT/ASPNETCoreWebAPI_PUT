using HelpDesk.Domain.Entities;

namespace ASPNETCoreWebAPI_CQRS.Application.Services;

public interface ITicketService
{
    Task<IReadOnlyList<Ticket>> GetTicketsAsync();
    Task<Ticket?> GetTicketAsync(Guid id);
    Task UpsertTicket(Ticket ticket);
}
