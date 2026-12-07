namespace ReventaBoliche.Api.Services;

public enum TipoError { Invalido, NoEncontrado, Prohibido, NoAutorizado }

/// <summary>Usuario autenticado que ejecuta la operación (se arma desde el JWT en el controlador).</summary>
public record UsuarioActual(int Id, bool EsAdmin);

/// <summary>
/// Resultado de una operación de negocio. Los servicios no conocen HTTP: devuelven éxito o un tipo de error
/// y el controlador lo traduce a 200/201/204, 400, 401, 403 o 404.
/// </summary>
public class Resultado<T>
{
    public bool Exito { get; private init; }
    public T? Valor { get; private init; }
    public TipoError? Error { get; private init; }
    public string? Mensaje { get; private init; }

    public static Resultado<T> Ok(T valor) => new() { Exito = true, Valor = valor };
    public static Resultado<T> Invalido(string mensaje) => new() { Error = TipoError.Invalido, Mensaje = mensaje };
    public static Resultado<T> NoEncontrado(string mensaje) => new() { Error = TipoError.NoEncontrado, Mensaje = mensaje };
    public static Resultado<T> Prohibido(string mensaje) => new() { Error = TipoError.Prohibido, Mensaje = mensaje };
    public static Resultado<T> NoAutorizado(string mensaje) => new() { Error = TipoError.NoAutorizado, Mensaje = mensaje };
}
