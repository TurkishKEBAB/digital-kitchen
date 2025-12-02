using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kiler.Controllers
{
	public class AccountController : Controller
	{
		[HttpGet]
		public IActionResult Login()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Login(string email, string password)
		{
			HttpContext.Session.SetString("IsLoggedIn", "true");
			TempData["Message"] = "Kiler'e hoş geldiniz! Tariflerinizi keşfetmek için hazırız.";
			return RedirectToAction("Dashboard", "App");
		}

		[HttpGet]
		public IActionResult Register()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Register(string firstName, string lastName, string regEmail, string regPassword)
		{
			HttpContext.Session.SetString("IsLoggedIn", "true");
			TempData["Message"] = "Kayıt tamamlandı. Panele yönlendiriliyorsunuz.";
			return RedirectToAction("Dashboard", "App");
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Index", "Home");
		}
	}
}
