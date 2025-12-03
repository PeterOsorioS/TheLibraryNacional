using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Implementations.Service
{
    public class HomeService : IHomeService
    {
        private readonly ILibroService _libroService;
        private readonly IEditorialService _editorialService;
        public HomeService(
            ILibroService libroService,
            IEditorialService editorialService)
        {
            _libroService = libroService;
            _editorialService = editorialService;
        }

        public async Task<HomeVM> GetHomeVMAsync()
        {
            var totalLibros = await _libroService.GetLibrosCount();
            var totalEditoriales = await _editorialService.GetEditorialesCount();
            var libros = await _libroService.GetAllLibrosAsync();
            var editoriales = await _editorialService.GetAllEditorialesAsync();

            return new HomeVM
            {
                TotalLibros = totalLibros.IsSuccess ? totalLibros.Value : 0,
                TotalEditoriales = totalEditoriales.IsSuccess ? totalEditoriales.Value : 0,
                Libros = libros.IsSuccess ? libros.Value : Enumerable.Empty<Libro>(),
                Editoriales = editoriales.IsSuccess ? editoriales.Value : Enumerable.Empty<Editorial>()
            };
        }

    }
}
