using System.Linq.Expressions;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.UnitOfWork;

namespace TheLibraryNacional.Service.Implementations.Service;

public class AutorService : IAutorService
{
    private readonly IUnitOfWork _unitOfWork;
    public AutorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> CreateAutorAsync(Autor autor)
    {
        try
        {
            if (autor is null)
                return Result<string>.Failure("No se encontro un autor valido.");

            await _unitOfWork.Autor.AddAsync(autor);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Autor creado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al crear el autor: {ex.Message}");
        }

    }

    public async Task<Result<string>> DeleteAutorAsync(int id)
    {
        try
        {
            var autor = await _unitOfWork.Autor.GetAsync<int>(id);

            if (autor is null)
                return Result<string>.Failure("No se encontró el autor.");

            await _unitOfWork.Autor.Remove(autor);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Autor eliminado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al eliminar el autor: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<Autor>>> GetAllAutoresAsync()
    {
        try
        {
            var autores = await _unitOfWork.Autor.GetAllAsync() ?? Enumerable.Empty<Autor>();
            return Result<IEnumerable<Autor>>.Success(autores);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Autor>>.Failure($"Error al obtener los autores: {ex.Message}");
        }
    }

    public async Task<Result<Autor>> GetAutorByIdAsync(int id)
    {
        try
        {
            var autor = await _unitOfWork.Autor.GetAsync(id);

            if (autor is null)
                return Result<Autor>.Failure("No se encontró el autor.");

            return Result<Autor>.Success(autor);
        }
        catch (Exception ex)
        {
            return Result<Autor>.Failure($"Error al obtener el autor: {ex.Message}");
        }
    }

    public async Task<Result<string>> UpdateAutorAsync(int id, Autor autor)
    {
        try
        {
            var autorExistente = await _unitOfWork.Autor.GetAsync(id);

            if (autorExistente is null)
                return Result<string>.Failure("El autor no existe.");

            autorExistente.Nombre = autor.Nombre;
            autorExistente.Apellidos = autor.Apellidos;

            var resultado = await _unitOfWork.Autor.Update(autorExistente);

            if(!resultado)
                return Result<string>.Failure("No se pudo actualizar el autor.");

            return Result<string>.Success("Autor actualizado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al actualizar el autor: {ex.Message}");
        }
    }

}
