using Microsoft.AspNetCore.Mvc;
using TheLibraryNacional.Domain.Common;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Service.Implementations.Service;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Controllers
{
    public class LibroController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly ILibroVMService _libroVMService;
        public LibroController(ILibroService libroService, ILibroVMService libroVMService)
        {
            _libroService = libroService;
            _libroVMService = libroVMService;
        }

        [HttpGet("CrearLibro")]
        public async Task<IActionResult> Create()
        {
            LibroVM libroVM = await _libroVMService.CrearLibroVMAsync();
            return View(libroVM);
        }

        [HttpPost("CrearLibro")]
        public async Task<IActionResult> Create(LibroVM libro)
        {
            LibroVM libroVM;
            if (!ModelState.IsValid)
            {
                libroVM = await _libroVMService.CrearLibroVMAsync(libro);
                return View(libroVM);
            }

            var libroCreado = await _libroVMService.CreateLibro(libro);

            if (libroCreado.IsSuccess)
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError(string.Empty, libroCreado.Value ?? "Ocurrió un error al crear el libro.");

            libroVM = await _libroVMService.CrearLibroVMAsync(libro);
            return View(libro);
        }

        [HttpGet("VerLibro/{isbn}")]
        public async Task<IActionResult> Details(int isbn)
        {
            var libroResultado = await _libroVMService.GetLibroVMByIdAsync(isbn);
            if (!libroResultado.IsSuccess)
                return RedirectToAction("Index", "Home");
            return View(libroResultado.Value);
        }

        [HttpGet("ActualizarLibro/{isbn}")]
        public async Task<IActionResult> Update(int isbn)
        {
            var libroResultado = await _libroVMService.GetLibroVMByIdAsync(isbn);
            if (!libroResultado.IsSuccess)
                return RedirectToAction("Index", "Home");
            return View(libroResultado.Value);
        }

        [HttpPost("ActualizarLibro/{isbn}")]
        public async Task<IActionResult> Update(int isbn, LibroVM libro)
        {
            LibroVM libroVM;

            if (isbn != libro.ISBN)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                libroVM = await _libroVMService.CrearLibroVMAsync(libro);
                return View(libroVM);
            }

            var resultado = await _libroVMService.UpdateLibro(isbn, libro);

            if (!resultado.IsSuccess)
            {
                libroVM = await _libroVMService.CrearLibroVMAsync(libro);
                ModelState.AddModelError(string.Empty, resultado.Error ?? "Error al actualizar el libro.");
                return View(libroVM);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _libroService.DeleteLibroAsync(id);

            if (!resultado.IsSuccess)
                return Json(new { success = false, message = resultado.Error });

            return Json(new { success = true, message = resultado.Value });
        }
    }
}
