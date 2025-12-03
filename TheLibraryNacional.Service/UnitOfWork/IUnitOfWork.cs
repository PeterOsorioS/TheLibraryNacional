using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheLibraryNacional.Service.Interfaces.Repositories;

namespace TheLibraryNacional.Service.UnitOfWork;

public interface IUnitOfWork
{
    public ILibroRepository Libro { get; }
    public IAutorRepository Autor { get; }
    public IEditorialRepository Editorial { get; }
    public IAuditoriaLibrosRepository AuditoriaLibros { get; }
    void Save();
    Task SaveAsync();
}
