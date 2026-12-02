using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Web.Controllers;

[Authorize]
public sealed class TicketsController(
    ITicketService ticketService,
    ICatalogoTicketsService catalogoService,
    UserManager<Usuario> userManager) : Controller
{
    [Authorize(Roles = "Usuario")]
    [HttpGet]
    public async Task<IActionResult> MisTickets(int page = 1, CancellationToken cancellationToken = default)
    {
        var usuario = await GetCurrentUserAsync();
        if (usuario == null)
        {
            return Challenge();
        }

        var paged = await ticketService.GetMyTicketsAsync(usuario.Id, page, 10, cancellationToken);
        return View(MapIndex(paged.Items, paged.PageNumber, paged.PageSize, paged.TotalCount, paged.TotalPages));
    }

    [Authorize(Roles = "Usuario")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateUserTicketViewModel());
    }

    [Authorize(Roles = "Usuario")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserTicketViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuario = await GetCurrentUserAsync();
        if (usuario == null)
        {
            return Challenge();
        }

        var result = await ticketService.CreateForUserAsync(usuario.Id, model.Titulo, model.Descripcion, cancellationToken);
        if (!result.EsExito)
        {
            ModelState.AddModelError(string.Empty, result.Mensaje!);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id = result.Valor!.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var usuario = await GetCurrentUserAsync();
        if (usuario == null)
        {
            return Challenge();
        }

        var result = User.IsInRole("Administrador")
            ? await ticketService.GetByIdAsync(id, cancellationToken)
            : await ticketService.GetOwnedByIdAsync(id, usuario.Id, cancellationToken);

        if (!result.EsExito)
        {
            return NotFound();
        }

        return View(MapTicket(result.Valor!));
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var paged = await ticketService.GetAllAsync(page, 10, cancellationToken);
        return View(MapIndex(paged.Items, paged.PageNumber, paged.PageSize, paged.TotalCount, paged.TotalPages));
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> AdminCreate(CancellationToken cancellationToken)
    {
        var model = new CreateAdminTicketViewModel();
        await PopulateCatalogsAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdminCreate(CreateAdminTicketViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCatalogsAsync(model, cancellationToken);
            return View(model);
        }

        var usuario = await GetCurrentUserAsync();
        if (usuario == null)
        {
            return Challenge();
        }

        var result = await ticketService.CreateForAdminAsync(
            usuario.Id,
            model.Titulo,
            model.Descripcion,
            model.EstadoTicketId,
            model.PrioridadTicketId,
            model.AsignadoId,
            model.FechaVencimiento,
            cancellationToken);

        if (!result.EsExito)
        {
            ModelState.AddModelError(string.Empty, result.Mensaje!);
            await PopulateCatalogsAsync(model, cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id = result.Valor!.Id });
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var result = await ticketService.GetByIdAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            return NotFound();
        }

        var ticket = result.Valor!;
        var model = new EditTicketViewModel
        {
            Titulo = ticket.Titulo,
            Descripcion = ticket.Descripcion,
            EstadoTicketId = ticket.EstadoTicketId,
            PrioridadTicketId = ticket.PrioridadTicketId,
            AsignadoId = ticket.AsignadoId,
            FechaVencimiento = ticket.FechaVencimiento,
        };

        await PopulateCatalogsAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTicketViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCatalogsAsync(model, cancellationToken);
            return View(model);
        }

        var result = await ticketService.UpdateAsync(
            id,
            model.Titulo,
            model.Descripcion,
            model.EstadoTicketId,
            model.PrioridadTicketId,
            model.AsignadoId,
            model.FechaVencimiento,
            cancellationToken);

        if (!result.EsExito)
        {
            ModelState.AddModelError(string.Empty, result.Mensaje!);
            await PopulateCatalogsAsync(model, cancellationToken);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await ticketService.DeleteAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            TempData["TicketError"] = result.Mensaje;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<Usuario?> GetCurrentUserAsync()
    {
        return await userManager.GetUserAsync(User);
    }

    private async Task PopulateCatalogsAsync(CreateAdminTicketViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Estados = await catalogoService.GetEstadosAsync(cancellationToken);
        ViewBag.Prioridades = await catalogoService.GetPrioridadesAsync(cancellationToken);
        ViewBag.Usuarios = await userManager.Users
            .OrderBy(usuario => usuario.NombreCompleto)
            .ToListAsync(cancellationToken);
    }

    private async Task PopulateCatalogsAsync(EditTicketViewModel model, CancellationToken cancellationToken)
    {
        ViewBag.Estados = await catalogoService.GetEstadosAsync(cancellationToken);
        ViewBag.Prioridades = await catalogoService.GetPrioridadesAsync(cancellationToken);
        ViewBag.Usuarios = await userManager.Users
            .OrderBy(usuario => usuario.NombreCompleto)
            .ToListAsync(cancellationToken);
    }

    private static TicketIndexViewModel MapIndex(IReadOnlyCollection<Ticket> items, int pageNumber, int pageSize, int totalCount, int totalPages)
    {
        return new TicketIndexViewModel
        {
            Items = items.Select(MapTicket).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
        };
    }

    private static TicketViewModel MapTicket(Ticket ticket)
    {
        return new TicketViewModel
        {
            Id = ticket.Id,
            Numero = ticket.Numero,
            Titulo = ticket.Titulo,
            Descripcion = ticket.Descripcion,
            Estado = ticket.EstadoTicket?.Nombre,
            Prioridad = ticket.PrioridadTicket?.Nombre,
            Creador = ticket.Creador?.NombreCompleto ?? string.Empty,
            Asignado = ticket.Asignado?.NombreCompleto,
            ResueltoPor = ticket.ResueltoPor?.NombreCompleto,
            CerradoPor = ticket.CerradoPor?.NombreCompleto,
            FechaCreacion = ticket.FechaCreacion,
            FechaActualizacion = ticket.FechaActualizacion,
            FechaResolucion = ticket.FechaResolucion,
            FechaCierre = ticket.FechaCierre,
            FechaVencimiento = ticket.FechaVencimiento,
        };
    }
}
