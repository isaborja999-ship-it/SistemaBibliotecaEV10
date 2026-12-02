using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;
using SistemaBiblioteca.Repositories;

namespace SistemaBiblioteca.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public Usuario Registrar(string documento, string nombre)
    {
        var usuario = new Usuario
        {
            Documento = documento.Trim(),
            Nombre = nombre.Trim(),
            Activo = true
        };
        Validar(usuario);
        _repositorio.Crear(usuario);
        return usuario;
    }

    public IReadOnlyList<Usuario> ObtenerTodos() => _repositorio.ObtenerTodos();

    public Usuario ObtenerPorId(long id) =>
        _repositorio.ObtenerPorId(id) ?? throw new EntidadNoEncontradaException("un usuario", id);

    public void Actualizar(long id, string documento, string nombre, bool activo)
    {
        var usuario = ObtenerPorId(id);
        usuario.Documento = documento.Trim();
        usuario.Nombre = nombre.Trim();
        usuario.Activo = activo;
        Validar(usuario);
        _repositorio.Actualizar(usuario);
    }

    public void Eliminar(long id)
    {
        if (!_repositorio.Eliminar(id))
            throw new EntidadNoEncontradaException("un usuario", id);
    }

    // ---------- Búsquedas ----------

    public Usuario? BuscarPorDocumento(string documento) =>
        _repositorio.ObtenerPorDocumento(documento.Trim());

    public IEnumerable<Usuario> BuscarPorNombre(string texto) =>
        _repositorio.ObtenerTodos()
            .Where(u => u.Nombre.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase));

    // ---------- Ordenaciones ----------

    public IEnumerable<Usuario> OrdenarPorNombre() =>
        _repositorio.ObtenerTodos().OrderBy(u => u.Nombre, StringComparer.OrdinalIgnoreCase);

    // ---------- KPIs ----------

    public long TotalUsuarios() => _repositorio.Contar();
    public long TotalActivos() => _repositorio.ContarActivos();

    private static void Validar(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Documento))
            throw new DatosInvalidosException("El documento es obligatorio.");
        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            throw new DatosInvalidosException("El nombre es obligatorio.");
    }
}
