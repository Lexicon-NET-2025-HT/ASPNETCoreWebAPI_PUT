using ASPNETCoreWebAPI_CQRS.Application.Services;
using ASPNETCoreWebAPI_CQRS.Dtos.Tickets;
using HelpDesk.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // GET /api/tickets
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketDto>>> GetAll()
    {
        // 1 - Skapa ticket
        var tickets = await _ticketService.GetTicketsAsync();
        
        var response = tickets.Select(ticket => new TicketDto(
            Id: ticket.Id,
            Title: ticket.Title,
            Description: ticket.Description,
            CreatedAt: ticket.CreatedAt));

        return Ok(response); // 200 OK
    }

    // GET /api/tickets/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketDto>> Get(Guid id)
    {
        // 1 - Skapa ticket
        var ticket = await _ticketService.GetTicketAsync(id);

        if (ticket is null) return NotFound(); // 404 Not Found

        var response = new TicketDto(
            Id: ticket.Id,
            Title: ticket.Title,
            Description: ticket.Description,
            CreatedAt: ticket.CreatedAt);

        return Ok(response); // 200 OK
    }

    // PUT /api/tickets/{guid}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Upsert(Guid id, UpsertTicketDto request)
    {
        if (id != request.Id) return BadRequest("Id in URL must match ID in request"); // 400 Bad Request

        // Kontrollera om den finns, i så fall ersätt (uppdatera) alla attribut
        var ticket = await _ticketService.GetTicketAsync(request.Id);

        if (ticket is not null)
        {
            ticket.Title = request.Title;
            ticket.Description = request.Description;
            ticket.CreatedAt = request.CreatedAt;

            await _ticketService.UpsertTicket(ticket);

            return NoContent(); // 204 No Content
        }

        ticket = new Ticket
        {
            Id = id,
            Title = request.Title,
            Description = request.Description,
            CreatedAt = request.CreatedAt,
        };

        await _ticketService.UpsertTicket(ticket);

        return Created(); // 201 Created
    }
}
