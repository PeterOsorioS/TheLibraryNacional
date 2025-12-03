using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Auditorias;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Domain.Entities.Libros;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Implementations.Service;

public class LibroVMService : ILibroVMService
{
    private readonly ILibroService _libroService;
    private readonly IAutorService _autorService;
    private readonly IEditorialService _editorialService;
    private readonly IAuditoriaService _auditoriaService;

    public LibroVMService(
        ILibroService libroService,
        IAutorService autorService,
        IEditorialService editorialService,
        IAuditoriaService auditoriaService)
    {
        _libroService = libroService;
        _autorService = autorService;
        _editorialService = editorialService;
        _auditoriaService = auditoriaService;
    }

    public async Task<LibroVM> CrearLibroVMAsync()
    {

        var autores = await _autorService.GetAllAutoresAsync();
        var editoriales = await _editorialService.GetAllEditorialesAsync();

        var autoresValue = autores.IsSuccess && autores.Value != null
            ? autores.Value
            : Enumerable.Empty<Autor>();

        var editorialesValue = editoriales.IsSuccess && autores.Value != null
            ? editoriales.Value
            : Enumerable.Empty<Editorial>();

        var libroVM = new LibroVM
        {
            Autores = autoresValue.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = string.Concat(a.Nombre ?? "", " ", a.Apellidos ?? "").Trim()
            }).ToList(),

            Editoriales = editorialesValue.Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Nombre ?? ""
            }).ToList()
        };

        libroVM.Autores ??= new List<SelectListItem>();
        libroVM.Editoriales ??= new List<SelectListItem>();
        return libroVM;
    }
    public async Task<LibroVM> CrearLibroVMAsync(LibroVM libroVM)
    {

        var autores = await _autorService.GetAllAutoresAsync();
        var editoriales = await _editorialService.GetAllEditorialesAsync();

        var autoresValue = autores.IsSuccess && autores.Value != null
            ? autores.Value
            : Enumerable.Empty<Autor>();

        var editorialesValue = editoriales.IsSuccess && autores.Value != null
            ? editoriales.Value
            : Enumerable.Empty<Editorial>();

        libroVM.Autores = autoresValue.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = string.Concat(a.Nombre ?? "", " ", a.Apellidos ?? "").Trim()
        }).ToList();

        libroVM.Editoriales = editorialesValue.Select(e => new SelectListItem
        {
            Value = e.Id.ToString(),
            Text = e.Nombre ?? ""
        }).ToList();

        libroVM.Autores ??= new List<SelectListItem>();
        libroVM.Editoriales ??= new List<SelectListItem>();
        return libroVM;
    }

    public async Task<Result<LibroVM>> GetLibroVMByIdAsync(int isbn)
    {
        var libroResult = await _libroService.GetLibroByIdAsync(isbn);

        if (!libroResult.IsSuccess || libroResult.Value == null)
            return Result<LibroVM>.Failure("Libro no encontrado.");

        var libro = libroResult.Value;
        var libroVM = new LibroVM
        {
            Titulo = libro.Titulo,
            EditorialId = libro.Editoriales_Id,
            ISBN = libro.ISBN,
            N_Paginas = libro.N_Paginas,
            Sinopsis = libro.Sinopsis,
            AutoresIds = libro.AutoresLibros.Select(al => al.Autores_Id).ToList()
        };
        var autores = await _autorService.GetAllAutoresAsync();
        var editoriales = await _editorialService.GetAllEditorialesAsync();

        libroVM.Autores = autores.IsSuccess && autores.Value != null
            ? autores.Value.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = string.Concat(a.Nombre ?? "", " ", a.Apellidos ?? "").Trim()
            }).ToList()
            : new List<SelectListItem>();

        libroVM.Editoriales = editoriales.IsSuccess && editoriales.Value != null
            ? editoriales.Value.Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Nombre ?? ""
            }).ToList()
            : new List<SelectListItem>();

        return Result<LibroVM>.Success(libroVM);
    }
    public async Task<Result<string>> CreateLibro(LibroVM libroVM)
    {
        if (libroVM == null)
            return Result<string>.Failure("El libro no puede ser nulo.");

        var libro = new Libro
        {
            Titulo = libroVM.Titulo,
            Editoriales_Id = libroVM.EditorialId,
            ISBN = libroVM.ISBN,
            N_Paginas = libroVM.N_Paginas,
            Sinopsis = libroVM.Sinopsis,
        };

        foreach (var autorId in libroVM.AutoresIds)
        {
            libro.AutoresLibros.Add(new AutorLibro
            {
                Autores_Id = autorId,
                Libros_ISBN = libro.ISBN
            });
        }

        var Auditoria = new AuditoriaLibros
        {
            Accion = "Creación",
            FechaAdicion = DateTime.Now,
            ISBN = libro.ISBN,
            EditorialId = libro.Editoriales_Id,
            NPaginas = libro.N_Paginas,
            Titulo = libro.Titulo,
            Sinopsis = libro.Sinopsis,
        };

        var registroAuditoria = await _auditoriaService.CrearAuditoria(Auditoria);
        return await _libroService.CreateLibroAsync(libro);
    }

    public async Task<Result<string>> UpdateLibro(int isbn, LibroVM libroVM)
    {
        if (libroVM == null)
            return Result<string>.Failure("El libro no puede ser nulo.");

        var libro = new Libro
        {
            Titulo = libroVM.Titulo,
            Editoriales_Id = libroVM.EditorialId,
            ISBN = libroVM.ISBN,
            N_Paginas = libroVM.N_Paginas,
            Sinopsis = libroVM.Sinopsis,
        };
        foreach (var autorId in libroVM.AutoresIds)
        {
            libro.AutoresLibros.Add(new AutorLibro
            {
                Autores_Id = autorId,
                Libros_ISBN = libro.ISBN
            });
        }
        return await _libroService.UpdateLibroAsync(isbn, libro);
    }
}
