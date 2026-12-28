using Microsoft.AspNetCore.Mvc;
using GhumanteApp.Services;

namespace GhumanteApp.Controllers
{
    public class ToolsController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public ToolsController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
