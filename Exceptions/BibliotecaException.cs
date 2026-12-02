namespace SistemaBiblioteca.Exceptions;

/// <summary>Excepción base de las reglas de negocio de la biblioteca.</summary>
public class BibliotecaException : Exception
{
    public BibliotecaException(string mensaje) : base(mensaje) { }
    public BibliotecaException(string mensaje, Exception inner) : base(mensaje, inner) { }
}

public class LibroNoDisponibleException : BibliotecaException
{
    public LibroNoDisponibleException(long libroId)
        : base($"El libro con id {libroId} no está disponible para préstamo.") { }
}

public class UsuarioInactivoException : BibliotecaException
{
    public UsuarioInactivoException(long usuarioId)
        : base($"El usuario con id {usuarioId} está inactivo y no puede realizar préstamos.") { }
}

public class EntidadNoEncontradaException : BibliotecaException
{
    public EntidadNoEncontradaException(string entidad, long id)
        : base($"No se encontró {entidad} con id {id}.") { }
}

public class RegistroDuplicadoException : BibliotecaException
{
    public RegistroDuplicadoException(string mensaje, Exception inner) : base(mensaje, inner) { }
}

public class DatosInvalidosException : BibliotecaException
{
    public DatosInvalidosException(string mensaje) : base(mensaje) { }
}

/// <summary>Error genérico de acceso a datos (envuelve SqliteException).</summary>
public class AccesoDatosException : BibliotecaException
{
    public AccesoDatosException(string mensaje, Exception inner) : base(mensaje, inner) { }
}
