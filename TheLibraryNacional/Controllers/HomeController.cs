using Microsoft.AspNetCore.Mvc;
using TheLibraryNacional.Service.Interfaces.Service;
using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Controllers
{
    public class HomeController : Controller
    {

        private readonly IHomeService _homeService;
        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            HomeVM homeVM = await _homeService.GetHomeVMAsync();
            return View(homeVM);
        }

    }
}
