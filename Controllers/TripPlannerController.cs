using Microsoft.AspNetCore.Mvc;
using GhumanteApp.Services;
using GhumanteApp.Models;

namespace GhumanteApp.Controllers
{
    public class TripPlannerController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public TripPlannerController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index()
        {
            var tripData = _ghumanteService.GetTripPlannerData();
            return View(tripData);
        }
    }
}
