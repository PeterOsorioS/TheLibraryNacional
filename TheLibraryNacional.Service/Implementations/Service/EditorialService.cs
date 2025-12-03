using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.UnitOfWork;

namespace TheLibraryNacional.Service.Implementations.Service;

public class EditorialService : IEditorialService
{
    private readonly IUnitOfWork _unitOfWork;
    public EditorialService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> CreateEditorialAsync(Editorial Editorial)
    {
        try
        {
            if (Editorial is null)
                return Result<string>.Failure("No se encontro un Editorial valido.");

            await _unitOfWork.Editorial.AddAsync(Editorial);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Editorial creado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al crear el Editorial: {ex.Message}");
        }

    }

    public async Task<Result<string>> DeleteEditorialAsync(int id)
    {
        try
        {
            var Editorial = await _unitOfWork.Editorial.GetAsync(id);

            if (Editorial is null)
                return Result<string>.Failure("No se encontró la Editorial.");

            await _unitOfWork.Editorial.Remove(Editorial);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Editorial eliminada correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al eliminar el Editorial: {ex.Message}");
        }
    }


    public async Task<Result<IEnumerable<Editorial>>> GetAllEditorialesAsync()
    {
        try
        {
            var Editoriales = await _unitOfWork.Editorial.GetAllAsync() ?? Enumerable.Empty<Editorial>();
            return Result<IEnumerable<Editorial>>.Success(Editoriales);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Editorial>>.Failure($"Error al obtener los Editoriales: {ex.Message}");
        }
    }

    public async Task<Result<int>> GetEditorialesCount()
    {
        try
        {
            int numeroEditorials = _unitOfWork.Editorial.GetAllCount();
            return Result<int>.Success(numeroEditorials);
        }
        catch (Exception ex)
        {
            return Result<int>.Failure($"Error al obtener la cantidad de Editorials: {ex.Message}");
        }
    }
    public async Task<Result<Editorial>> GetEditorialByIdAsync(int id)
    {
        try
        {
            var Editorial = await _unitOfWork.Editorial.GetAsync<int>(id);

            if (Editorial is null)
                return Result<Editorial>.Failure("No se encontró el Editorial.");

            return Result<Editorial>.Success(Editorial);
        }
        catch (Exception ex)
        {
            return Result<Editorial>.Failure($"Error al obtener el Editorial: {ex.Message}");
        }
    }


    public async Task<Result<string>> UpdateEditorialAsync(int id, Editorial Editorial)
    {
        try
        {
            var EditorialExistente = await _unitOfWork.Editorial.GetAsync(id);

            if (EditorialExistente is null)
                return Result<string>.Failure("El Editorial no existe.");

            EditorialExistente.Nombre = Editorial.Nombre;
            EditorialExistente.Sede = Editorial.Sede;

            //_unitOfWork.Editorial.Update(EditorialExistente);
            await _unitOfWork.SaveAsync();

            return Result<string>.Success("Editorial actualizado correctamente.");
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al actualizar el Editorial: {ex.Message}");
        }
    }
}
