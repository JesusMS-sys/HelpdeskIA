using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.Dtos.Tickets;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Web.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public sealed class ApiTicketsController(ITicketService ticketService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<TicketResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyCollection<TicketResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var usuarioId))
        {
            return Unauthorized();
        }

        var paged = await ticketService.GetMyTicketsAsync(usuarioId, 1, 100, cancellationToken);
        var response = paged.Items.Select(MapResponse).ToList();
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<TicketResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TicketResponseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var usuarioId))
        {
            return Unauthorized();
        }

        var result = await ticketService.GetOwnedByIdAsync(id, usuarioId, cancellationToken);
        if (!result.EsExito)
        {
            return NotFound();
        }

        return Ok(MapResponse(result.Valor!));
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<TicketResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TicketResponseDto>> Create(CreateTicketRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!TryGetUserId(out var usuarioId))
        {
            return Unauthorized();
        }

        var result = await ticketService.CreateForAdminAsync(
            usuarioId,
            request.Titulo,
            request.Descripcion,
            request.EstadoTicketId,
            request.PrioridadTicketId,
            null,
            request.FechaVencimiento,
            cancellationToken);

        if (!result.EsExito)
        {
            return ValidationProblem(detail: result.Mensaje, statusCode: StatusCodes.Status400BadRequest);
        }

        var response = MapResponse(result.Valor!);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    private bool TryGetUserId(out int usuarioId)
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return int.TryParse(claimValue, out usuarioId);
    }

    private static TicketResponseDto MapResponse(HelpDeskIA.Entidades.Ticket ticket)
    {
        return new TicketResponseDto(
            ticket.Id,
            ticket.Numero,
            ticket.Titulo,
            ticket.Descripcion,
            ticket.EstadoTicketId,
            ticket.EstadoTicket?.Nombre,
            ticket.PrioridadTicketId,
            ticket.PrioridadTicket?.Nombre,
            ticket.FechaCreacion,
            ticket.FechaVencimiento);
    }
}
