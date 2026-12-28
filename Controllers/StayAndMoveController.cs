using Microsoft.AspNetCore.Mvc;
using GhumanteApp.Services;
using GhumanteApp.Models;

namespace GhumanteApp.Controllers
{
    public class StayAndMoveController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public StayAndMoveController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        public IActionResult Index(string destinationName = "Pashupatinath Temple")
        {
            ViewBag.SelectedDestination = destinationName;
            ViewBag.Hotels = _ghumanteService.GetAllHotels();
            return View();
        }

        [HttpPost]
        public IActionResult BookRide(string pickup, string drop, string vehicle)
        {
            TempData["SuccessMessage"] = $"Ride Requested from '{pickup}' to '{drop}' via {vehicle}! Driver Bikram Thapa (Ba 2 Pa 4819) assigned. ETA: 5 minutes.";
            return RedirectToAction("Index", new { destinationName = drop });
        }

        [HttpPost]
        public IActionResult BookHotel(int hotelId)
        {
            var hotel = _ghumanteService.GetHotelById(hotelId);
            if (hotel != null)
            {
                TempData["SuccessMessage"] = $"Hotel Booking Confirmed! '{hotel.Name}' — Check-in today. Total: ${hotel.PricePerNightUSD}/night (NPR {hotel.PriceNPR}).";
            }
            return RedirectToAction("Index");
        }
    }
}
