using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.UnitOfWork;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Implementations.Service;

public class LibroService : ILibroService
{
    private readonly IUnitOfWork _unitOfWork;
    public LibroService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> CreateLibroAsync(Libro Libro)
    {
        try
        {
            if (Libro is null)
                return Result<string>.Failure("No se encontro un Libro valido.");

            await _unitOfWork.Libro.AddAsync(Libro);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Libro creado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al crear el Libro: {ex.Message}");
        }

    }

    public async Task<Result<string>> DeleteLibroAsync(int id)
    {
        try
        {
            var Libro = await _unitOfWork.Libro.GetAsync<int>(id);

            if (Libro is null)
                return Result<string>.Failure("No se encontró el Libro.");

            await _unitOfWork.Libro.Remove(Libro);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Libro eliminado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al eliminar el Libro: {ex.Message}");
        }
    }


    public async Task<Result<IEnumerable<Libro>>> GetAllLibrosAsync()
    {
        try
        {
            Func<IQueryable<Libro>, IQueryable<Libro>> includes = q =>
                q.Include(l => l.Editorial)
                 .Include(l => l.AutoresLibros)
                    .ThenInclude(al => al.Autor);

            var Libroes = await _unitOfWork.Libro.GetAllAsync(includes: includes) ?? Enumerable.Empty<Libro>();
            return Result<IEnumerable<Libro>>.Success(Libroes);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Libro>>.Failure($"Error al obtener los Libroes: {ex.Message}");
        }
    }

    public async Task<Result<int>> GetLibrosCount()
    {
        try
        {
            int numeroLibros = _unitOfWork.Libro.GetAllCount();
            return Result<int>.Success(numeroLibros);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al obtener la cantidad de Libros: {ex.Message}");
        }
    }
    public async Task<Result<Libro>> GetLibroByIdAsync(int id)
    {
        try
        {
            Func<IQueryable<Libro>, IQueryable<Libro>> includes = q =>
                q.Include(l => l.Editorial)
                 .Include(l => l.AutoresLibros)
                    .ThenInclude(al => al.Autor);

            var Libro = await _unitOfWork.Libro.GetFirstOrDefaultAsync(
                includes: includes, filter: l => l.ISBN == id);

            if (Libro is null)
                return Result<Libro>.Failure("No se encontró el Libro.");

            return Result<Libro>.Success(Libro);
        }
        catch (Exception ex)
        {
            return Result<Libro>.Failure($"Error al obtener el Libro: {ex.Message}");
        }
    }


    public async Task<Result<string>> UpdateLibroAsync(int isbn, Libro libroVM)
    {
        try
        {
            await _unitOfWork.Libro.Update( libroVM);

            return Result<string>.Success("Libro actualizado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al actualizar el libro: {ex.Message}");
        }
    }
}
