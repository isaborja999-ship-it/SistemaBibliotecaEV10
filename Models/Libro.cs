namespace SistemaBiblioteca.Models;

public class Libro
{
    public long Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Anio { get; set; }
    public bool Disponible { get; set; } = true;

    public override string ToString() =>
        $"[{Id}] {Titulo} - {Autor} ({Anio}) | ISBN: {Isbn} | {(Disponible ? "Disponible" : "Prestado")}";
}
