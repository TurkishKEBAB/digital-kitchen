using Kiler.Models;
using Kiler.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kiler.Controllers
{
	public class AccountController : Controller
	{
		private readonly IAuthenticationService _authService;

		public AccountController(IAuthenticationService authService)
		{
			_authService = authService;
		}

		[HttpGet]
		public IActionResult Login()
		{
			// Eğer kullanıcı zaten login'se redirect et
			if (HttpContext.Session.GetString("IsLoggedIn") == "true")
			{
				return RedirectToAction("Dashboard", "App");
			}
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Login(LoginViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (_authService.Login(model.Email, model.Password, out var user))
			{
				_authService.SetUserSession(HttpContext, user!);
				TempData["Message"] = $"Hoş geldiniz, {user!.FirstName}! Kiler'e başarıyla giriş yaptınız.";

				// Rol'e göre yönlendir
				if (user.Role == UserRole.Admin || user.Role == UserRole.Editor)
				{
					return RedirectToAction("Dashboard", "Admin");
				}

				return RedirectToAction("Dashboard", "App");
			}

			ModelState.AddModelError(string.Empty, "Email veya şifre hatalı.");
			return View(model);
		}

		[HttpGet]
		public IActionResult Register()
		{
			// Eğer kullanıcı zaten login'se redirect et
			if (HttpContext.Session.GetString("IsLoggedIn") == "true")
			{
				return RedirectToAction("Dashboard", "App");
			}
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Register(RegisterViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			if (_authService.UserExists(model.Email))
			{
				ModelState.AddModelError(nameof(model.Email), "Bu email adresi zaten kayıtlı.");
				return View(model);
			}

			if (_authService.Register(model.FirstName, model.LastName, model.Email, model.Password, out var user))
			{
				_authService.SetUserSession(HttpContext, user!);
				TempData["Message"] = "Kayıt başarılı! Panele yönlendiriliyorsunuz.";
				return RedirectToAction("Dashboard", "App");
			}

			ModelState.AddModelError(string.Empty, "Kayıt sırasında bir hata oluştu. Lütfen tekrar deneyin.");
			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Logout()
		{
			_authService.ClearSession(HttpContext);
			TempData["Message"] = "Başarıyla çıkış yaptınız.";
			return RedirectToAction("Index", "Home");
		}
	}
}
