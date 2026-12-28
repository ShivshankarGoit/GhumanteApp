using Microsoft.AspNetCore.Mvc;
using GhumanteApp.Services;

namespace GhumanteApp.Controllers
{
    public class EmergencyController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public EmergencyController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index(double userLat = 27.7172, double userLng = 85.3240)
        {
            var hospitals = _ghumanteService.GetHospitalsNearby(userLat, userLng);
            return View(hospitals);
        }
    }
}
