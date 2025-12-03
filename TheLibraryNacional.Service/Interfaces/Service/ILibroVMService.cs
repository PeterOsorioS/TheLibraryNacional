using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface ILibroVMService
{
    public Task<LibroVM> CrearLibroVMAsync();
    public Task<LibroVM> CrearLibroVMAsync(LibroVM libroVM);
    public Task<Result<string>> CreateLibro(LibroVM libroVM);
    public Task<Result<LibroVM>> GetLibroVMByIdAsync(int isbn);
    public Task<Result<string>> UpdateLibro(int isbn, LibroVM libroVM);
}
