using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Persistence.Repositories.Common;
using TheLibraryNacional.Service.Interfaces.Repositories;

namespace TheLibraryNacional.Persistence.Repositories.Implementations;

public class EditorialRepository : Repository<Editorial>, IEditorialRepository
{
    private readonly AppDbContext _db;
    public EditorialRepository(AppDbContext db) : base(db)
    {
        _db = db;
    }

    public async Task<bool> Update(Editorial editorial)
    {
        _db.Editoriales.Update(editorial);
        var result = await _db.SaveChangesAsync();
        return result > 0;
    }
}
