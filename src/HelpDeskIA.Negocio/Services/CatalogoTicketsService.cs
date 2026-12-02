using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Negocio.Services;

public sealed class CatalogoTicketsService(
    IEstadoTicketRepository estadoRepository,
    IPrioridadTicketRepository prioridadRepository) : ICatalogoTicketsService
{
    public Task<IReadOnlyCollection<EstadoTicket>> GetEstadosAsync(CancellationToken cancellationToken = default)
    {
        return estadoRepository.GetAllAsync(cancellationToken);
    }

    public Task<IReadOnlyCollection<PrioridadTicket>> GetPrioridadesAsync(CancellationToken cancellationToken = default)
    {
        return prioridadRepository.GetAllAsync(cancellationToken);
    }

    public async Task<Result<EstadoTicket>> GetEstadoByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var estado = await estadoRepository.GetByIdAsync(id, cancellationToken);
        return estado == null
            ? Result<EstadoTicket>.Fallo("ESTADO_NO_ENCONTRADO", "El estado no existe.")
            : Result<EstadoTicket>.Exito(estado);
    }

    public async Task<Result<PrioridadTicket>> GetPrioridadByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var prioridad = await prioridadRepository.GetByIdAsync(id, cancellationToken);
        return prioridad == null
            ? Result<PrioridadTicket>.Fallo("PRIORIDAD_NO_ENCONTRADA", "La prioridad no existe.")
            : Result<PrioridadTicket>.Exito(prioridad);
    }

    public async Task<Result<EstadoTicket>> CreateEstadoAsync(string nombre, CancellationToken cancellationToken = default)
    {
        var validation = ValidateName(nombre);
        if (!validation.EsExito)
        {
            return Result<EstadoTicket>.Fallo(validation.CodigoError!, validation.Mensaje!);
        }

        var normalizedName = nombre.Trim();
        if (await estadoRepository.ExistsByNameAsync(normalizedName, cancellationToken: cancellationToken))
        {
            return Result<EstadoTicket>.Fallo("ESTADO_DUPLICADO", "Ya existe un estado con ese nombre.");
        }

        var estado = await estadoRepository.CreateAsync(new EstadoTicket
        {
            Nombre = normalizedName,
        }, cancellationToken);
        return Result<EstadoTicket>.Exito(estado);
    }

    public async Task<Result<PrioridadTicket>> CreatePrioridadAsync(string nombre, CancellationToken cancellationToken = default)
    {
        var validation = ValidateName(nombre);
        if (!validation.EsExito)
        {
            return Result<PrioridadTicket>.Fallo(validation.CodigoError!, validation.Mensaje!);
        }

        var normalizedName = nombre.Trim();
        if (await prioridadRepository.ExistsByNameAsync(normalizedName, cancellationToken: cancellationToken))
        {
            return Result<PrioridadTicket>.Fallo("PRIORIDAD_DUPLICADA", "Ya existe una prioridad con ese nombre.");
        }

        var prioridad = await prioridadRepository.CreateAsync(new PrioridadTicket
        {
            Nombre = normalizedName,
        }, cancellationToken);
        return Result<PrioridadTicket>.Exito(prioridad);
    }

    public async Task<Result> UpdateEstadoAsync(int id, string nombre, CancellationToken cancellationToken = default)
    {
        var validation = ValidateName(nombre);
        if (!validation.EsExito)
        {
            return validation;
        }

        var estado = await estadoRepository.GetByIdAsync(id, cancellationToken);
        if (estado == null)
        {
            return Result.Fallo("ESTADO_NO_ENCONTRADO", "El estado no existe.");
        }

        var normalizedName = nombre.Trim();
        if (await estadoRepository.ExistsByNameAsync(normalizedName, id, cancellationToken))
        {
            return Result.Fallo("ESTADO_DUPLICADO", "Ya existe un estado con ese nombre.");
        }

        estado.Nombre = normalizedName;
        estado.FechaActualizacion = DateTime.UtcNow;
        await estadoRepository.UpdateAsync(estado, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> UpdatePrioridadAsync(int id, string nombre, CancellationToken cancellationToken = default)
    {
        var validation = ValidateName(nombre);
        if (!validation.EsExito)
        {
            return validation;
        }

        var prioridad = await prioridadRepository.GetByIdAsync(id, cancellationToken);
        if (prioridad == null)
        {
            return Result.Fallo("PRIORIDAD_NO_ENCONTRADA", "La prioridad no existe.");
        }

        var normalizedName = nombre.Trim();
        if (await prioridadRepository.ExistsByNameAsync(normalizedName, id, cancellationToken))
        {
            return Result.Fallo("PRIORIDAD_DUPLICADA", "Ya existe una prioridad con ese nombre.");
        }

        prioridad.Nombre = normalizedName;
        prioridad.FechaActualizacion = DateTime.UtcNow;
        await prioridadRepository.UpdateAsync(prioridad, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> DeleteEstadoAsync(int id, CancellationToken cancellationToken = default)
    {
        var estado = await estadoRepository.GetByIdAsync(id, cancellationToken);
        if (estado == null)
        {
            return Result.Fallo("ESTADO_NO_ENCONTRADO", "El estado no existe.");
        }

        if (await estadoRepository.IsInUseAsync(id, cancellationToken))
        {
            return Result.Fallo("ESTADO_EN_USO", "El estado está asociado a tickets y no puede eliminarse.");
        }

        await estadoRepository.DeleteAsync(estado, cancellationToken);
        return Result.Exito();
    }

    public async Task<Result> DeletePrioridadAsync(int id, CancellationToken cancellationToken = default)
    {
        var prioridad = await prioridadRepository.GetByIdAsync(id, cancellationToken);
        if (prioridad == null)
        {
            return Result.Fallo("PRIORIDAD_NO_ENCONTRADA", "La prioridad no existe.");
        }

        if (await prioridadRepository.IsInUseAsync(id, cancellationToken))
        {
            return Result.Fallo("PRIORIDAD_EN_USO", "La prioridad está asociada a tickets y no puede eliminarse.");
        }

        await prioridadRepository.DeleteAsync(prioridad, cancellationToken);
        return Result.Exito();
    }

    private static Result ValidateName(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return Result.Fallo("NOMBRE_OBLIGATORIO", "El nombre es obligatorio.");
        }

        if (nombre.Trim().Length > 450)
        {
            return Result.Fallo("NOMBRE_DEMASIADO_LARGO", "El nombre no puede superar 450 caracteres.");
        }

        return Result.Exito();
    }
}
