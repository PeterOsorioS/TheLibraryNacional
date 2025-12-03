using TheLibraryNacional.Domain.Entities.Libros;

namespace TheLibraryNacional.Domain.Entities.Autores;

public class AutorLibro
{
    public int Autores_Id { get; set; }
    public Autor Autor { get; set; }
    public int Libros_ISBN { get; set; }
    public Libro Libro { get; set; }
}
