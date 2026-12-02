using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.ViewModels.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Web.Controllers;

[Authorize(Roles = "Administrador")]
public sealed class PrioridadesTicketController(ICatalogoTicketsService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var prioridades = await service.GetPrioridadesAsync(cancellationToken);
        var model = prioridades.Select(prioridad => new PrioridadTicketViewModel
        {
            Id = prioridad.Id,
            Nombre = prioridad.Nombre,
            FechaCreacion = prioridad.FechaCreacion,
            FechaActualizacion = prioridad.FechaActualizacion,
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PrioridadTicketInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrioridadTicketInputViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await service.CreatePrioridadAsync(model.Nombre, cancellationToken);
        if (!result.EsExito)
        {
            ModelState.AddModelError(nameof(model.Nombre), result.Mensaje!);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetPrioridadByIdAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            return NotFound();
        }

        return View(new PrioridadTicketInputViewModel { Nombre = result.Valor!.Nombre });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PrioridadTicketInputViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await service.UpdatePrioridadAsync(id, model.Nombre, cancellationToken);
        if (!result.EsExito)
        {
            ModelState.AddModelError(nameof(model.Nombre), result.Mensaje!);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeletePrioridadAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            TempData["CatalogError"] = result.Mensaje;
        }

        return RedirectToAction(nameof(Index));
    }
}
