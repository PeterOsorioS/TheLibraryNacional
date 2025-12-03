using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;

namespace TheLibraryNacional.Domain.Entities.Libros;

public class Libro
{
    public int ISBN { get; set; }
    public int Editoriales_Id { get; set; }
    public Editorial Editorial { get; set; }
    public string Titulo { get; set; }
    public string Sinopsis { get; set; }
    public string N_Paginas { get; set; }
    public ICollection<AutorLibro> AutoresLibros { get; set; } = new List<AutorLibro>();
}
