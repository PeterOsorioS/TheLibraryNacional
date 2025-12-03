using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Editoriales;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface IEditorialService
{
    Task<Result<string>> CreateEditorialAsync(Editorial Editorial);
    Task<Result<string>> DeleteEditorialAsync(int id);
    Task<Result<IEnumerable<Editorial>>> GetAllEditorialesAsync();
    Task<Result<int>> GetEditorialesCount();
    Task<Result<Editorial>> GetEditorialByIdAsync(int id);
    public Task<Result<string>> UpdateEditorialAsync(int id, Editorial Editorial);
}
