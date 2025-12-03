using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Service.Common;

namespace TheLibraryNacional.Service.Interfaces.Repositories;

public interface IAutorRepository : IRepository<Autor>
{
    public Task<bool> Update(Autor autor);
}
