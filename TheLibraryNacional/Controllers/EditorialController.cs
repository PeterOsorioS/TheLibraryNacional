using Microsoft.AspNetCore.Mvc;
using TheLibraryNacional.Domain.Entities.Autores;
using TheLibraryNacional.Domain.Entities.Editoriales;
using TheLibraryNacional.Service.Implementations.Service;
using TheLibraryNacional.Service.Interfaces.Service;

namespace TheLibraryNacional.Controllers
{
    public class EditorialController : Controller
    {
        private readonly IEditorialService _editorialService;
        public EditorialController(IEditorialService editorialService)
        {
            _editorialService = editorialService;
        }

        [HttpGet("CrearEditorial")]
        public IActionResult Create()
        {
            var editorial = new Editorial();
            return View(editorial);
        }

        [HttpPost("CrearEditorial")]
        public async Task<IActionResult> Create(Editorial editorial)
        {
            if (!ModelState.IsValid)
                return View(editorial);

            var editorialCreada = await _editorialService.CreateEditorialAsync(editorial);

            if (editorialCreada.IsSuccess)
                return RedirectToAction("Index","Home");

            ModelState.AddModelError(string.Empty, editorialCreada.Value ?? "Ocurrió un error al crear la editorial.");
            return View(editorial);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _editorialService.DeleteEditorialAsync(id);

            if (!resultado.IsSuccess)
                return Json(new { success = false, message = resultado.Error });

            return Json(new { success = true, message = resultado.Value });
        }

        [HttpGet("VerEditorial/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var editorialResultado = await _editorialService.GetEditorialByIdAsync(id);
            if (!editorialResultado.IsSuccess)
                return RedirectToAction("Index", "Home");
            return View(editorialResultado.Value);
        }

        [HttpGet("ActualizarEditorial/{id}")]
        public async Task<IActionResult> Update(int id)
        {
            var editorialResultado = await _editorialService.GetEditorialByIdAsync(id);
            if (!editorialResultado.IsSuccess)
                return RedirectToAction("Index", "Home");
            return View(editorialResultado.Value);
        }

        [HttpPost("ActualizarEditorial/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, Editorial editorial)
        {
            if (id != editorial.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(editorial);

            var resultado = await _editorialService.UpdateEditorialAsync(id, editorial);

            if (!resultado.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, resultado.Error ?? "Error al actualizar el autor.");
                return View(editorial);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
