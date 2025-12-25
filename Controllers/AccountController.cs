using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Kiler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Kiler.Controllers
{
	public class AccountController : Controller
	{
		private readonly KilerContext _context; //DB’den Users tablosuna erişim.
		private readonly IConfiguration _configuration; //appsettings.json gibi config dosyalarından değer okumak (Admin hesabı).

		public AccountController(KilerContext context, IConfiguration configuration)
		{
			_context = context;
			_configuration = configuration;
		}

		[HttpGet]
		public IActionResult Login() //Login sayfasını açar.
		{
			return View(new LoginViewModel()); //Boş bir model ile view'ı döner.
		}

		[HttpPost] //Login formu gönderildiğinde çalışır.
		[ValidateAntiForgeryToken] //kötü niyetli istekleri engellemek için.
		public async Task<IActionResult> Login(LoginViewModel model) 
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var normalizedEmail = model.Email.Trim().ToLowerInvariant();

            //Admin kullanıcıyı DB’de tutmaktan ziyade config üzerinden yöneterek hızlı bir admin erişimi sağladık
			if (TryHandleAdminLogin(normalizedEmail, model.Password))
			{
				TempData["Message"] = "Admin paneline hos geldiniz.";
				return RedirectToAction("Pending", "Admin");
			}

           //AsNoTracking() performans için: sadece okuma var, güncelleme yok.
			var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalizedEmail);

			if (user == null || !VerifyPassword(user.PasswordHash, model.Password))
			{
				ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
				return View(model);
			}

			SignInUser(user);
			TempData["Message"] = $"Tekrar hoş geldin, {user.FirstName}!";
			return RedirectToAction("Dashboard", "App");
		}

		[HttpGet]
		public IActionResult Register()
		{
			return View(new RegisterViewModel());
		}

		[HttpPost]
		[ValidateAntiForgeryToken] 
		public async Task<IActionResult> Register(RegisterViewModel model)
		{
			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var normalizedEmail = model.Email.Trim().ToLowerInvariant();
			//AnyAsync hızlıdır: sadece var mı yok mu bakar.
			var exists = await _context.Users.AnyAsync(u => u.Email == normalizedEmail);
			if (exists)
			{
				ModelState.AddModelError(nameof(model.Email), "Bu e-posta ile kayıtlı kullanıcı zaten var.");
				return View(model);
			}

			var user = new UserAccount
			{
				FirstName = model.FirstName.Trim(),
				LastName = model.LastName.Trim(),
				Email = normalizedEmail,
				//Şifre plain text saklanmıyor. Hash olarak DB’ye yazılıyor.
				PasswordHash = HashPassword(model.Password)
			};

            //Yeni kullanıcıyı DB’ye ekle ve kaydet.
			_context.Users.Add(user);
			await _context.SaveChangesAsync();

			SignInUser(user);
			TempData["Message"] = "Kaydın tamamlandı. Panele yönlendiriliyorsun.";
			return RedirectToAction("Dashboard", "App");
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Index", "Home");
		}

        //yardımcı fonksiyonlar
		private void SignInUser(UserAccount user)
		{
			HttpContext.Session.SetString("IsLoggedIn", "true");
			HttpContext.Session.Remove("IsAdmin");
			HttpContext.Session.SetInt32("UserId", user.Id);
			HttpContext.Session.SetString("UserName", user.FirstName);
			var fullName = $"{user.FirstName} {user.LastName}".Trim();
			HttpContext.Session.SetString("FullName", string.IsNullOrWhiteSpace(fullName) ? user.FirstName : fullName);
		}

		private void SignInAdmin(string displayName)
		{
			HttpContext.Session.SetString("IsLoggedIn", "true");
			HttpContext.Session.SetString("IsAdmin", "true");
			HttpContext.Session.Remove("UserId");
			HttpContext.Session.SetString("UserName", displayName);
			HttpContext.Session.SetString("FullName", displayName);
		}

		private static string HashPassword(string password)
		{
			//Password → SHA256 hash → hex string.
			using var sha = SHA256.Create();
			var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
			return Convert.ToHexString(bytes);
		}

		private static bool VerifyPassword(string storedHash, string password)
		{
			return storedHash == HashPassword(password);
		}

		private bool TryHandleAdminLogin(string normalizedEmail, string password)
		{
			var section = _configuration.GetSection("AdminAccount");
			var adminEmail = section["Email"]?.Trim().ToLowerInvariant();
			var adminPassword = section["Password"];
			if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrEmpty(adminPassword))
			{
				return false;
			}

			if (adminEmail == normalizedEmail && adminPassword == password)
			{
				var displayName = section["DisplayName"];
				SignInAdmin(string.IsNullOrWhiteSpace(displayName) ? "Admin" : displayName);
				return true;
			}

			return false;
		}
	}
}
