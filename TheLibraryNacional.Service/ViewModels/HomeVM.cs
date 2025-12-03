using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Domain.Entities.Libros;

namespace TheLibraryNacional.Service.ViewModels;

public class HomeVM
{
    public int TotalLibros { get; set; }
    public int TotalEditoriales { get; set; }
    public IEnumerable<Libro> Libros { get; set; }
    public IEnumerable<Editorial> Editoriales { get; set; }
}
