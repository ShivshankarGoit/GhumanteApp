using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using GhumanteApp.Models;
using GhumanteApp.Services;

namespace GhumanteApp.Controllers
{
    public class PlacesController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public PlacesController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        // Main Explore Action with 10 km Radius Proximity Filter
        public IActionResult Index(double userLat = 27.7172, double userLng = 85.3240, double radiusKm = 10.0, string category = "all")
        {
            // Retrieve logged in user session if present
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var userName = HttpContext.Session.GetString("UserName");

            // Execute T-SQL Spatial 10 km radius filter query
            var nearbyPlaces = _ghumanteService.GetPlacesWithinRadius(userLat, userLng, radiusKm, category);

            var viewModel = new LocationRadiusSearchViewModel
            {
                UserLat = userLat,
                UserLng = userLng,
                RadiusKm = radiusKm,
                CategoryFilter = category,
                NearbyPlaces = nearbyPlaces,
                IsLoggedIn = !string.IsNullOrEmpty(userEmail),
                LoggedInUserName = userName ?? "Guest Tourist"
            };

            return View(viewModel);
        }

        // Place Knowledge Panel Modal
        public IActionResult Details(int id)
        {
            var place = _ghumanteService.GetPlaceById(id);
            if (place == null) return NotFound();

            return View(place);
        }
    }
}
