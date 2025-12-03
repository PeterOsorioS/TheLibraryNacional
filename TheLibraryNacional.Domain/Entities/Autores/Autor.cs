namespace TheLibraryNacional.Domain.Entities.Autores;

public class Autor
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public ICollection<AutorLibro> AutoresLibros { get; set; } = new List<AutorLibro>();
}
