namespace HelpDeskIA.Negocio.Common;

public sealed class Result
{
    private Result(bool esExito, string? codigoError, string? mensaje)
    {
        EsExito = esExito;
        CodigoError = codigoError;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public string? CodigoError { get; }

    public string? Mensaje { get; }

    public static Result Exito() => new(true, null, null);

    public static Result Fallo(string codigoError, string mensaje) => new(false, codigoError, mensaje);
}
