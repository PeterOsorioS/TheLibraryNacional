using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Libros;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface ILibroService
{
    Task<Result<string>> CreateLibroAsync(Libro libro);
    Task<Result<string>> DeleteLibroAsync(int id);
    Task<Result<IEnumerable<Libro>>> GetAllLibrosAsync();
    Task<Result<int>> GetLibrosCount();
    Task<Result<Libro>> GetLibroByIdAsync(int id);
    Task<Result<string>> UpdateLibroAsync(int isbn, Libro Libro);
}
