using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Persistence.Repositories.Implementations;
using TheLibraryNacional.Service.Interfaces.Repositories;
using TheLibraryNacional.Service.UnitOfWork;

namespace TheLibraryNacional.Persistence.UnitOfWorkS;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public UnitOfWork(AppDbContext db)
    {
        _db = db;
        Libro = new LibroRepository(_db);
        Autor = new AutorRepository(_db);
        Editorial = new EditorialRepository(_db);
        AuditoriaLibros = new AuditoriaLibroRepository(_db);
    }
    public ILibroRepository Libro { get; private set; }

    public IAutorRepository Autor { get; private set; }

    public IEditorialRepository Editorial { get; private set; }

    public IAuditoriaLibrosRepository AuditoriaLibros { get; private set; }

    public void Dispose()
    {
        _db.Dispose();
    }

    public void Save()
    {
        _db.SaveChanges();
    }

    public async Task SaveAsync()
    {
        await _db.SaveChangesAsync();
    }
}
