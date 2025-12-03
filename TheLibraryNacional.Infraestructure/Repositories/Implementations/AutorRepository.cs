using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Persistence.Repositories.Common;
using TheLibraryNacional.Service.Interfaces.Repositories;

namespace TheLibraryNacional.Persistence.Repositories.Implementations;

public class AutorRepository : Repository<Autor>, IAutorRepository
{
    private readonly AppDbContext _db;
    public AutorRepository(AppDbContext db) : base(db)
    {
        _db = db;
    }
    public async Task<bool> Update(Autor autor)
    {
        _db.Autores.Update(autor);
        var result = await _db.SaveChangesAsync();
        return result > 0;
    }
}
