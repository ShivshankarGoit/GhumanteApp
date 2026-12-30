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

        // Main Explore Action with City Selector, Place/City Search, and Proximity Filter
        public IActionResult Index(
            double userLat = 27.7172,
            double userLng = 85.3240,
            double radiusKm = 10.0,
            string category = "all",
            string? city = null,
            string? q = null)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            var userName = HttpContext.Session.GetString("UserName");

            var selectedCity = string.IsNullOrWhiteSpace(city) ? "Kathmandu" : city.Trim();
            (userLat, userLng) = selectedCity.ToLowerInvariant() switch
            {
                "pokhara" => (28.2096, 83.9595),
                "bhaktapur" => (27.6720, 85.4281),
                "chitwan" => (27.5290, 84.4239),
                "lumbini" => (27.4735, 83.2763),
                "janakpur" => (26.7304, 85.9257),
                "mustang" => (28.8168, 83.8725),
                "ilam" => (26.9103, 87.9214),
                "rara" => (29.5367, 82.0733),
                "bardiya" => (28.4232, 81.3800),
                _ => (userLat, userLng)
            };

            var effectiveRadius = !string.IsNullOrWhiteSpace(q) ? 1000.0 : radiusKm;
            var nearbyPlaces = _ghumanteService.GetPlacesWithinRadius(userLat, userLng, effectiveRadius, category);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                nearbyPlaces = nearbyPlaces
                    .Where(p => p.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                             || p.NepaliName.Contains(term, StringComparison.OrdinalIgnoreCase)
                             || p.District.Contains(term, StringComparison.OrdinalIgnoreCase)
                             || p.ShortDescription.Contains(term, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.SelectedCity = selectedCity;
            ViewBag.SearchQuery = q ?? string.Empty;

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
