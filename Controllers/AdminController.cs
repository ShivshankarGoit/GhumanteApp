using GhumanteApp.Models;
using GhumanteApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace GhumanteApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public AdminController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index()
        {
            ViewBag.Places = _ghumanteService.GetAllPlaces();
            ViewBag.Hotels = _ghumanteService.GetAllHotels();
            ViewBag.Restaurants = _ghumanteService.GetAllRestaurants();
            ViewBag.Hospitals = _ghumanteService.GetAllHospitals();
            ViewBag.Users = _ghumanteService.GetAllUsers();
            return View();
        }

        [HttpPost]
        public IActionResult AddPlace(
            string name,
            string nepaliName,
            string categoryName,
            string district,
            string shortDescription,
            string entryFeeForeigner,
            string entryFeeSAARC,
            string entryFeeDomestic,
            bool isHeritage,
            double latitude = 27.7172,
            double longitude = 85.3240,
            string? image = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["InfoMessage"] = "Place name is required.";
                return RedirectToAction(nameof(Index));
            }

            var categoryId = categoryName?.ToLowerInvariant() switch
            {
                "heritage" => 1,
                "nature" => 2,
                "pilgrimage" => 3,
                "adventure" => 4,
                _ => 1
            };

            _ghumanteService.AddPlace(new Place
            {
                Name = name.Trim(),
                NepaliName = string.IsNullOrWhiteSpace(nepaliName) ? name.Trim() : nepaliName.Trim(),
                CategoryId = categoryId,
                CategoryName = string.IsNullOrWhiteSpace(categoryName) ? "heritage" : categoryName.Trim().ToLowerInvariant(),
                District = string.IsNullOrWhiteSpace(district) ? "Kathmandu" : district.Trim(),
                ShortDescription = string.IsNullOrWhiteSpace(shortDescription) ? "Verified Kathmandu destination." : shortDescription.Trim(),
                EntryFeeForeigner = string.IsNullOrWhiteSpace(entryFeeForeigner) ? "Free" : entryFeeForeigner.Trim(),
                EntryFeeSAARC = string.IsNullOrWhiteSpace(entryFeeSAARC) ? "Free" : entryFeeSAARC.Trim(),
                EntryFeeDomestic = string.IsNullOrWhiteSpace(entryFeeDomestic) ? "Free" : entryFeeDomestic.Trim(),
                IsHeritage = isHeritage,
                Latitude = latitude,
                Longitude = longitude,
                Rating = 4.7,
                ReviewsCount = 1,
                IsVerified = true,
                Image = image ?? string.Empty
            });

            TempData["SuccessMessage"] = $"Added \"{name}\" to Ghumante Places.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeletePlace(int id)
        {
            if (_ghumanteService.DeletePlace(id))
            {
                TempData["SuccessMessage"] = "Place removed.";
            }
            else
            {
                TempData["InfoMessage"] = "Place not found.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult AddHotel(
            string name,
            string locationAddress,
            string category,
            int pricePerNightUSD,
            int stars = 4,
            string amenities = "Free WiFi, Breakfast",
            string description = "Verified Kathmandu hotel.",
            double latitude = 27.7150,
            double longitude = 85.3120)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["InfoMessage"] = "Hotel name is required.";
                return RedirectToAction(nameof(Index));
            }

            var priceNPR = (int)Math.Round(pricePerNightUSD * 133.5);
            _ghumanteService.AddHotel(new Hotel
            {
                Name = name.Trim(),
                LocationAddress = string.IsNullOrWhiteSpace(locationAddress) ? "Kathmandu" : locationAddress.Trim(),
                Category = string.IsNullOrWhiteSpace(category) ? "Boutique" : category.Trim(),
                PricePerNightUSD = Math.Max(10, pricePerNightUSD),
                PriceNPR = Math.Max(1335, priceNPR),
                Stars = stars,
                Rating = 4.6,
                ReviewsCount = 1,
                Amenities = amenities,
                Description = description,
                Latitude = latitude,
                Longitude = longitude
            });

            TempData["SuccessMessage"] = $"Added hotel \"{name}\".";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteHotel(int id)
        {
            TempData[_ghumanteService.DeleteHotel(id) ? "SuccessMessage" : "InfoMessage"] =
                _ghumanteService.DeleteHotel(id) ? "Hotel removed." : "Hotel not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult AddRestaurant(
            string name,
            string locationAddress,
            string cuisineTypes,
            string dietaryTypes,
            string priceRange,
            string specialty,
            double latitude = 27.7150,
            double longitude = 85.3120)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["InfoMessage"] = "Restaurant name is required.";
                return RedirectToAction(nameof(Index));
            }

            _ghumanteService.AddRestaurant(new Restaurant
            {
                Name = name.Trim(),
                LocationAddress = string.IsNullOrWhiteSpace(locationAddress) ? "Kathmandu" : locationAddress.Trim(),
                CuisineTypes = string.IsNullOrWhiteSpace(cuisineTypes) ? "Nepali" : cuisineTypes.Trim(),
                DietaryTypes = string.IsNullOrWhiteSpace(dietaryTypes) ? "Vegetarian Friendly" : dietaryTypes.Trim(),
                PriceRange = string.IsNullOrWhiteSpace(priceRange) ? "$$" : priceRange.Trim(),
                Specialty = string.IsNullOrWhiteSpace(specialty) ? "Local & international dishes." : specialty.Trim(),
                Rating = 4.7,
                ReviewsCount = 1,
                Latitude = latitude,
                Longitude = longitude
            });

            TempData["SuccessMessage"] = $"Added restaurant \"{name}\".";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteRestaurant(int id)
        {
            var removed = _ghumanteService.DeleteRestaurant(id);
            TempData[removed ? "SuccessMessage" : "InfoMessage"] = removed ? "Restaurant removed." : "Restaurant not found.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult AddHospital(
            string name,
            string address,
            string phone,
            string emergencyHotline,
            string specialties,
            bool is24Hours = true,
            double latitude = 27.7172,
            double longitude = 85.3240)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["InfoMessage"] = "Hospital name is required.";
                return RedirectToAction(nameof(Index));
            }

            _ghumanteService.AddHospital(new Hospital
            {
                Name = name.Trim(),
                Address = string.IsNullOrWhiteSpace(address) ? "Kathmandu" : address.Trim(),
                Phone = string.IsNullOrWhiteSpace(phone) ? "102" : phone.Trim(),
                EmergencyHotline = string.IsNullOrWhiteSpace(emergencyHotline) ? "102" : emergencyHotline.Trim(),
                Specialties = string.IsNullOrWhiteSpace(specialties) ? "24/7 Emergency Care" : specialties.Trim(),
                Is24Hours = is24Hours,
                Latitude = latitude,
                Longitude = longitude
            });

            TempData["SuccessMessage"] = $"Added hospital \"{name}\".";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteHospital(int id)
        {
            var removed = _ghumanteService.DeleteHospital(id);
            TempData[removed ? "SuccessMessage" : "InfoMessage"] = removed ? "Hospital removed." : "Hospital not found.";
            return RedirectToAction(nameof(Index));
        }
    }
}
