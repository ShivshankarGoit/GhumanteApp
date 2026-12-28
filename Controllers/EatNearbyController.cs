using Microsoft.AspNetCore.Mvc;
using GhumanteApp.Services;
using GhumanteApp.Models;

namespace GhumanteApp.Controllers
{
    public class EatNearbyController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public EatNearbyController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index(string cuisine = "all")
        {
            // Default user location: Thamel Center, Kathmandu
            var restaurants = _ghumanteService.GetNearbyRestaurants(27.7172, 85.3240, cuisine);
            ViewBag.SelectedCuisine = cuisine;
            return View(restaurants);
        }
    }
}
