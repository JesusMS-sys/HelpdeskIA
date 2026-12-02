using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Web.ViewModels.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Web.Controllers;

[Authorize(Roles = "Administrador")]
public sealed class EstadosTicketController(ICatalogoTicketsService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var estados = await service.GetEstadosAsync(cancellationToken);
        var model = estados.Select(estado => new EstadoTicketViewModel
        {
            Id = estado.Id,
            Nombre = estado.Nombre,
            FechaCreacion = estado.FechaCreacion,
            FechaActualizacion = estado.FechaActualizacion,
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EstadoTicketInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EstadoTicketInputViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await service.CreateEstadoAsync(model.Nombre, cancellationToken);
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
        var result = await service.GetEstadoByIdAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            return NotFound();
        }

        return View(new EstadoTicketInputViewModel { Nombre = result.Valor!.Nombre });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EstadoTicketInputViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await service.UpdateEstadoAsync(id, model.Nombre, cancellationToken);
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
        var result = await service.DeleteEstadoAsync(id, cancellationToken);
        if (!result.EsExito)
        {
            TempData["CatalogError"] = result.Mensaje;
        }

        return RedirectToAction(nameof(Index));
    }
}
