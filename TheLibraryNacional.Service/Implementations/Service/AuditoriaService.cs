using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Auditorias;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.UnitOfWork;

namespace TheLibraryNacional.Service.Implementations.Service;

public class AuditoriaService : IAuditoriaService
{
    private readonly IUnitOfWork _unitOfWork;
    public AuditoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<string>> CrearAuditoria(AuditoriaLibros auditoria)
    {
        try
        {
            await _unitOfWork.AuditoriaLibros.AddAsync(auditoria);
            await _unitOfWork.SaveAsync();
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Error al crear la auditoría: {ex.Message}");
        }

        return Result<string>.Success("Auditoría creada exitosamente.");
    }
}
