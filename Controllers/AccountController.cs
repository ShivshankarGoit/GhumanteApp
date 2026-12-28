using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using GhumanteApp.Models;
using GhumanteApp.Services;

namespace GhumanteApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly GhumanteService _ghumanteService;

        public AccountController(GhumanteService ghumanteService)
        {
            _ghumanteService = ghumanteService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _ghumanteService.Authenticate(model.Email, model.Password);
            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", user.FullName);
                HttpContext.Session.SetString("UserLat", user.Latitude.ToString());
                HttpContext.Session.SetString("UserLng", user.Longitude.ToString());

                TempData["SuccessMessage"] = $"Welcome back, {user.FullName}! Location set to Kathmandu.";
                return RedirectToAction("Index", "Places", new { radiusKm = 10.0 });
            }

            ModelState.AddModelError("", "Invalid Email or Password. Demo Credentials: tourist@ghumante.np / Password123!");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _ghumanteService.Register(model.FullName, model.Email, model.Password, model.Nationality);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.FullName);
            HttpContext.Session.SetString("UserLat", user.Latitude.ToString());
            HttpContext.Session.SetString("UserLng", user.Longitude.ToString());

            TempData["SuccessMessage"] = $"Registration Successful! Account created for {user.FullName}.";
            return RedirectToAction("Index", "Places", new { radiusKm = 10.0 });
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["InfoMessage"] = "Logged out successfully.";
            return RedirectToAction("Login");
        }
    }
}
