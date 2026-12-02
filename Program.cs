using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;
using SistemaBiblioteca.Repositories;
using SistemaBiblioteca.Services;

namespace SistemaBiblioteca;

public static class Program
{
    private static LibroService _libroService = null!;
    private static UsuarioService _usuarioService = null!;
    private static PrestamoService _prestamoService = null!;

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            // 1. Base de datos
            var database = new Database();
            database.Initialize();

            // 2. Repositorios (reciben Database por constructor)
            ILibroRepository libroRepo = new LibroRepository(database);
            IUsuarioRepository usuarioRepo = new UsuarioRepository(database);
            var prestamoRepo = new PrestamoRepository(database); // implementa IPrestamoRepository e IPrestamoTransacciones

            // 3. Servicios (reciben las interfaces por constructor)
            _libroService = new LibroService(libroRepo);
            _usuarioService = new UsuarioService(usuarioRepo);
            _prestamoService = new PrestamoService(prestamoRepo, prestamoRepo, libroRepo, usuarioRepo);

            Console.WriteLine($"Base de datos: {database.RutaArchivo}");
            MenuPrincipal();
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"\n[Error de base de datos] {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[Error inesperado] {ex.Message}");
        }
    }

    // ================================================================
    // MENÚS
    // ================================================================

    private static void MenuPrincipal()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("""

                ===== SISTEMA DE BIBLIOTECA =====
                1. Libros
                2. Usuarios
                3. Préstamos y devoluciones
                4. Estadísticas (KPIs)
                0. Salir
                """);
            switch (LeerTexto("Opción"))
            {
                case "1": Ejecutar(MenuLibros); break;
                case "2": Ejecutar(MenuUsuarios); break;
                case "3": Ejecutar(MenuPrestamos); break;
                case "4": Ejecutar(MostrarEstadisticas); break;
                case "0": salir = true; Console.WriteLine("¡Hasta pronto! Los datos quedaron guardados."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        }
    }

    private static void MenuLibros()
    {
        Console.WriteLine("""

            --- LIBROS ---
            1. Registrar libro
            2. Listar todos
            3. Buscar por ISBN
            4. Buscar por título
            5. Buscar por autor
            6. Ordenar por título
            7. Ordenar por año
            8. Actualizar libro
            9. Eliminar libro
            0. Volver
            """);
        switch (LeerTexto("Opción"))
        {
            case "1":
                var nuevo = _libroService.Registrar(
                    LeerTexto("ISBN"), LeerTexto("Título"), LeerTexto("Autor"), LeerEntero("Año"));
                Console.WriteLine($"Libro registrado: {nuevo}");
                break;
            case "2": Imprimir(_libroService.ObtenerTodos()); break;
            case "3":
                var porIsbn = _libroService.BuscarPorIsbn(LeerTexto("ISBN"));
                Console.WriteLine(porIsbn?.ToString() ?? "No se encontró ningún libro con ese ISBN.");
                break;
            case "4": Imprimir(_libroService.BuscarPorTitulo(LeerTexto("Título"))); break;
            case "5": Imprimir(_libroService.BuscarPorAutor(LeerTexto("Autor"))); break;
            case "6": Imprimir(_libroService.OrdenarPorTitulo()); break;
            case "7": Imprimir(_libroService.OrdenarPorAnio()); break;
            case "8":
                _libroService.Actualizar(
                    LeerEntero("Id del libro"), LeerTexto("Nuevo ISBN"), LeerTexto("Nuevo título"),
                    LeerTexto("Nuevo autor"), LeerEntero("Nuevo año"));
                Console.WriteLine("Libro actualizado.");
                break;
            case "9":
                _libroService.Eliminar(LeerEntero("Id del libro"));
                Console.WriteLine("Libro eliminado.");
                break;
            case "0": break;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }

    private static void MenuUsuarios()
    {
        Console.WriteLine("""

            --- USUARIOS ---
            1. Registrar usuario
            2. Listar todos
            3. Buscar por documento
            4. Buscar por nombre
            5. Ordenar por nombre
            6. Actualizar usuario
            7. Eliminar usuario
            0. Volver
            """);
        switch (LeerTexto("Opción"))
        {
            case "1":
                var nuevo = _usuarioService.Registrar(LeerTexto("Documento"), LeerTexto("Nombre"));
                Console.WriteLine($"Usuario registrado: {nuevo}");
                break;
            case "2": Imprimir(_usuarioService.ObtenerTodos()); break;
            case "3":
                var porDoc = _usuarioService.BuscarPorDocumento(LeerTexto("Documento"));
                Console.WriteLine(porDoc?.ToString() ?? "No se encontró ningún usuario con ese documento.");
                break;
            case "4": Imprimir(_usuarioService.BuscarPorNombre(LeerTexto("Nombre"))); break;
            case "5": Imprimir(_usuarioService.OrdenarPorNombre()); break;
            case "6":
                _usuarioService.Actualizar(
                    LeerEntero("Id del usuario"), LeerTexto("Nuevo documento"), LeerTexto("Nuevo nombre"),
                    LeerTexto("¿Activo? (s/n)").Equals("s", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine("Usuario actualizado.");
                break;
            case "7":
                _usuarioService.Eliminar(LeerEntero("Id del usuario"));
                Console.WriteLine("Usuario eliminado.");
                break;
            case "0": break;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }

    private static void MenuPrestamos()
    {
        Console.WriteLine("""

            --- PRÉSTAMOS ---
            1. Registrar préstamo
            2. Registrar devolución
            3. Listar todos
            4. Buscar por estado (Activo / Devuelto)
            5. Ver vencidos
            6. Ordenar por fecha límite
            7. Eliminar préstamo (solo devueltos)
            0. Volver
            """);
        switch (LeerTexto("Opción"))
        {
            case "1":
                var prestamo = _prestamoService.RegistrarPrestamo(
                    LeerEntero("Id del libro"), LeerEntero("Id del usuario"), LeerEntero("Días de préstamo"));
                Console.WriteLine($"Préstamo registrado: {prestamo}");
                break;
            case "2":
                _prestamoService.RegistrarDevolucion(LeerEntero("Id del préstamo"));
                Console.WriteLine("Devolución registrada.");
                break;
            case "3": Imprimir(_prestamoService.ObtenerTodos()); break;
            case "4":
                if (Enum.TryParse<EstadoPrestamo>(LeerTexto("Estado"), ignoreCase: true, out var estado))
                    Imprimir(_prestamoService.BuscarPorEstado(estado));
                else
                    Console.WriteLine("Estado no válido. Use Activo o Devuelto.");
                break;
            case "5": Imprimir(_prestamoService.ObtenerVencidos()); break;
            case "6": Imprimir(_prestamoService.OrdenarPorFechaLimite()); break;
            case "7":
                _prestamoService.Eliminar(LeerEntero("Id del préstamo"));
                Console.WriteLine("Préstamo eliminado.");
                break;
            case "0": break;
            default: Console.WriteLine("Opción no válida."); break;
        }
    }

    private static void MostrarEstadisticas()
    {
        Console.WriteLine($"""

            --- ESTADÍSTICAS ---
            Total de libros:            {_libroService.TotalLibros()}
            Libros disponibles:         {_libroService.TotalDisponibles()}
            Año promedio de publicación: {_libroService.PromedioAnioPublicacion():F1}
            Total de usuarios:          {_usuarioService.TotalUsuarios()}
            Usuarios activos:           {_usuarioService.TotalActivos()}
            Total de préstamos:         {_prestamoService.TotalPrestamos()}
            Préstamos activos:          {_prestamoService.TotalActivos()}
            Préstamos vencidos:         {_prestamoService.TotalVencidos()}
            """);
    }

    // ================================================================
    // UTILIDADES
    // ================================================================

    /// <summary>Ejecuta una acción y garantiza que ninguna excepción detenga la aplicación.</summary>
    private static void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (BibliotecaException ex)
        {
            Console.WriteLine($"[Aviso] {ex.Message}");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            Console.WriteLine("[Error] Los datos violan una restricción de la base de datos (duplicado o relación existente).");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"[Error de base de datos] {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Error inesperado] {ex.Message}");
        }
    }

    private static void Imprimir<T>(IEnumerable<T> elementos)
    {
        var lista = elementos.ToList();
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay resultados.");
            return;
        }
        foreach (var elemento in lista)
            Console.WriteLine(elemento);
    }

    private static string LeerTexto(string etiqueta)
    {
        Console.Write($"{etiqueta}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static int LeerEntero(string etiqueta)
    {
        while (true)
        {
            if (int.TryParse(LeerTexto(etiqueta), out var valor))
                return valor;
            Console.WriteLine("Ingrese un número entero válido.");
        }
    }
}
