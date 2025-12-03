using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Service.Common;

namespace TheLibraryNacional.Service.Interfaces.Repositories;

public interface IEditorialRepository : IRepository<Editorial>
{
    public Task<bool> Update(Editorial editorial);
}
