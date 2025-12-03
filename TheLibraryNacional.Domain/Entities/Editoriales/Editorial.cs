using TheLibraryNacional.Domain.Entities.Libros;

namespace TheLibraryNacional.Domain.Entities.Editoriales;

public class Editorial
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Sede { get; set; }
    public ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
