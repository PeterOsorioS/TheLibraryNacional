using Microsoft.AspNetCore.Mvc;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Service.Implementations.Service;
using TheLibraryNacional.Service.Interfaces.Service;

namespace TheLibraryNacional.Controllers
{
    public class AutorController : Controller
    {
        private readonly IAutorService _autorService;
        public AutorController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var autores = await _autorService.GetAllAutoresAsync();
            return View(autores.Value);
        }

        [HttpGet("CrearAutor")]
        public IActionResult Create()
        {
            var autor = new Autor();
            return View(autor);
        }

        [HttpPost("CrearAutor")]
        public async Task<IActionResult> Create(Autor autor)
        {
            if (!ModelState.IsValid)
                return View(autor);

            var autorCreado = await _autorService.CreateAutorAsync(autor);

            if (autorCreado.IsSuccess)
                return RedirectToAction("Index");


            ModelState.AddModelError(string.Empty, autorCreado.Value ?? "Ocurrió un error al crear el autor.");
            return View(autor);
        }

        [HttpGet("ActualizarAutor/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var autorResultado = await _autorService.GetAutorByIdAsync(id);

            if (!autorResultado.IsSuccess)
                return RedirectToAction("Index");

            return View(autorResultado.Value);
        }

        [HttpPost("ActualizarAutor/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Autor autor)
        {
            if (id != autor.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(autor);

            var resultado = await _autorService.UpdateAutorAsync(id, autor);

            if (!resultado.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, resultado.Error ?? "Error al actualizar el autor.");
                return View(autor);
            }

            return RedirectToAction("Index");
        }

        [HttpGet("VerAutor")]
        public async Task<IActionResult> Details(int id)
        {
            var autorResultado = await _autorService.GetAutorByIdAsync(id);
            if (!autorResultado.IsSuccess)
                return RedirectToAction("Index");
            return View(autorResultado.Value);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _autorService.DeleteAutorAsync(id);

            if (!resultado.IsSuccess)
                return Json(new { success = false, message = resultado.Error });


            return Json(new { success = true, message = resultado.Value });
        }

    }
}
