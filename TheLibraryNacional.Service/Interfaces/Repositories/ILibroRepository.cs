using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Service.Common;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Interfaces.Repositories;

public interface ILibroRepository : IRepository<Libro>
{
    public Task<bool> Update(Libro libro);
}
