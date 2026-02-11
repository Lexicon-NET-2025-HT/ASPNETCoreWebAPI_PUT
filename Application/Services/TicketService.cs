using ASPNETCoreWebAPI_CQRS.Application.Repositories;
using HelpDesk.Domain.Entities;

namespace ASPNETCoreWebAPI_CQRS.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task UpsertTicket(Ticket ticket)
    {
        var existingTicket = await _ticketRepository.GetByIdAsync(ticket.Id);

        if (existingTicket is not null)
        {
            existingTicket.Title = ticket.Title;
            existingTicket.Description = ticket.Description;
            existingTicket.CreatedAt = ticket.CreatedAt;

            await _ticketRepository.Update(existingTicket);
            return;
        }

        await _ticketRepository.AddAsync(ticket);
    }

    public async Task<Ticket?> GetTicketAsync(Guid id)
        => await _ticketRepository.GetByIdAsync(id);

    public async Task<IReadOnlyList<Ticket>> GetTicketsAsync()
        => await _ticketRepository.GetAllAsync();    
}
