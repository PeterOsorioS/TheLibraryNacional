using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Persistence.Data;
using TheLibraryNacional.Persistence.Repositories.Common;
using TheLibraryNacional.Service.Interfaces.Repositories;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Persistence.Repositories.Implementations;

public class LibroRepository : Repository<Libro>, ILibroRepository
{
    private readonly AppDbContext _db;
    public LibroRepository(AppDbContext db) : base(db)
    {
        _db = db;
    }
    public async Task<bool> Update(Libro libro)
    {
        var libroExistente = await _db.Libros
            .Include(l => l.AutoresLibros)
            .FirstOrDefaultAsync(l => l.ISBN == libro.ISBN);

        if (libroExistente == null)
            return false;

        libroExistente.Titulo = libro.Titulo;
        libroExistente.Editoriales_Id = libro.Editoriales_Id;
        libroExistente.N_Paginas = libro.N_Paginas;
        libroExistente.Sinopsis = libro.Sinopsis;

        var nuevosAutoresIds = libro.AutoresLibros.Select(a => a.Autores_Id).ToList();

        libroExistente.AutoresLibros
            .Where(al => !nuevosAutoresIds.Contains(al.Autores_Id))
            .ToList()
            .ForEach(al => libroExistente.AutoresLibros.Remove(al));

        var autoresExistentesIds = libroExistente.AutoresLibros.Select(al => al.Autores_Id).ToList();
        foreach (var autorId in nuevosAutoresIds.Except(autoresExistentesIds))
        {
            libroExistente.AutoresLibros.Add(new AutorLibro
            {
                Autores_Id = autorId,
                Libros_ISBN = libroExistente.ISBN
            });
        }

        // Guardar cambios, no llamar a Update()
        var result = await _db.SaveChangesAsync();
        return result > 0;
    }

}
