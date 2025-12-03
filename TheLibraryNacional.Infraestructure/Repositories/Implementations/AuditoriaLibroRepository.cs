using System;
using System.Collections.Generic;
using System.Linq;
using TheLibraryNacional.Domain.Entities.Auditorias;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Persistence.Repositories.Common;
using TheLibraryNacional.Service.Interfaces.Repositories;

namespace TheLibraryNacional.Persistence.Repositories.Implementations;

public class AuditoriaLibroRepository : Repository<AuditoriaLibros>, IAuditoriaLibrosRepository
{
    private readonly AppDbContext _db;
    public AuditoriaLibroRepository(AppDbContext db):base(db)
    {
        _db = db;
    }
}
