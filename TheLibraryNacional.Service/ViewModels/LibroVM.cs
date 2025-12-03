
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TheLibraryNacional.Service.ViewModels;

public  class LibroVM
{
    public string Titulo { get; set; }
    public int EditorialId { get; set; }
    public List<SelectListItem> Editoriales { get; set; } = new();

    public List<int> AutoresIds { get; set; } = new();
    public List<SelectListItem> Autores { get; set; } = new();

    public int ISBN { get; set; }
    public string N_Paginas { get; set; }
    public string Sinopsis { get; set; }
}
