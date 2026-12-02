namespace HelpDeskIA.Negocio.Common;

public sealed class Result<T>
{
    private Result(bool esExito, T? valor, string? codigoError, string? mensaje)
    {
        EsExito = esExito;
        Valor = valor;
        CodigoError = codigoError;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public T? Valor { get; }

    public string? CodigoError { get; }

    public string? Mensaje { get; }

    public static Result<T> Exito(T valor) => new(true, valor, null, null);

    public static Result<T> Fallo(string codigoError, string mensaje) => new(false, default, codigoError, mensaje);
}
