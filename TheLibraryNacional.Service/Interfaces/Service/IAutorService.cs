using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Autores;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface IAutorService
{
    Task<Result<IEnumerable<Autor>>> GetAllAutoresAsync();
    Task<Result<Autor>> GetAutorByIdAsync(int id);
    Task<Result<string>> CreateAutorAsync(Autor autor);
    Task<Result<string>> UpdateAutorAsync(int id, Autor autor);
    Task<Result<string>> DeleteAutorAsync(int id);
}
