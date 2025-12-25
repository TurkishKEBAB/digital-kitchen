using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kiler.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kiler.Controllers
{
	public class AdminController : Controller
	{
		private readonly KilerContext _context;
		private const string PlaceholderImage = "/images/recipes/placeholder.png";

		public AdminController(KilerContext context)
		{
			_context = context;
		}

		private async Task<AdminDashboardViewModel> BuildModelAsync(string menu)
		{
			var recipes = await _context.Recipes
				.AsNoTracking() //Veritabanından takip etmeden çekiyoruz.
				.OrderByDescending(r => r.CreatedAt) //En yeni tarif en üstte.
				.ToListAsync();

			var users = await _context.Users.AsNoTracking().ToListAsync();
			//Id -> Ad Soyad şeklinde bir dictionary yapılıyor.Tarif listesinde her tarif için kullanıcı adını hızlı bulmak.
			var userLookup = users.ToDictionary(
				u => u.Id,
				u => $"{u.FirstName} {u.LastName}".Trim());

			var categories = await _context.Categories.AsNoTracking().ToListAsync();
			if (!categories.Any())
			{
				var distinctCats = recipes.Select(r => r.Category).Distinct().ToList();
				categories = distinctCats.Select((c, i) => new Category { Id = i + 1, Name = c }).ToList();
			}

			var adminRecipes = recipes.Select(r => new AdminRecipe
			{
				Id = r.Id,
				Title = r.Title,
				Author = userLookup.TryGetValue(r.UserId, out var name) && !string.IsNullOrWhiteSpace(name)
					? name
					: $"Kullanıcı #{r.UserId}",
				Category = r.Category,
				Status = string.IsNullOrWhiteSpace(r.AdminStatus) ? "Pending" : r.AdminStatus,
				SubmittedAt = r.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
				LastUpdated = r.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
				ImagePath = string.IsNullOrWhiteSpace(r.ImagePath) ? PlaceholderImage : r.ImagePath,
				Reason = r.AdminRejectionReason ?? string.Empty
			}).ToList();

			var adminUsers = users.Select(u => new AdminUser
			{
				Id = u.Id.ToString(),
				Name = $"{u.FirstName} {u.LastName}".Trim(),
				Email = u.Email,
				Role = "Kullanıcı",
				Status = "Active",
				LastLogin = u.CreatedAt.ToString("yyyy-MM-dd HH:mm")
			}).ToList();

			var adminCategories = categories.Select(c => new AdminCategory
			{
				Name = c.Name,
				Description = string.Empty,
				Status = "Aktif",
				CreatedAt = DateTime.UtcNow.ToString("dd.MM.yyyy")
			}).ToList();

			return new AdminDashboardViewModel
			{
				ActiveMenu = menu,
				Recipes = adminRecipes,
				Users = adminUsers,
				Categories = adminCategories
			};
		}

		public async Task<IActionResult> Pending()
		{
			ViewData["AdminActive"] = "Pending"; //Hangi menünün aktif olduğunu belirtir
			return View("RecipesPending", await BuildModelAsync("Pending"));
		}

		public async Task<IActionResult> Approved()
		{
			ViewData["AdminActive"] = "Approved";
			return View("RecipesApproved", await BuildModelAsync("Approved"));
		}

		public async Task<IActionResult> Rejected()
		{
			ViewData["AdminActive"] = "Rejected";
			return View("RecipesRejected", await BuildModelAsync("Rejected"));
		}

		public async Task<IActionResult> All()
		{
			ViewData["AdminActive"] = "All";
			return View("RecipesAll", await BuildModelAsync("All"));
		}

		public async Task<IActionResult> Users()
		{
			ViewData["AdminActive"] = "Users";
			return View("Users", await BuildModelAsync("Users"));
		}

		public async Task<IActionResult> Categories()
		{
			ViewData["AdminActive"] = "Categories";
			return View("Categories", await BuildModelAsync("Categories"));
		}

		public async Task<IActionResult> Settings()
		{
			ViewData["AdminActive"] = "Settings";
			return View("Settings", await BuildModelAsync("Settings"));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Approve(int id)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				recipe.AdminStatus = "Approved";
				recipe.AdminRejectionReason = null;
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Pending));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Reject(int id, string? reason)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				recipe.AdminStatus = "Rejected";
				recipe.AdminRejectionReason = string.IsNullOrWhiteSpace(reason) ? "Reddedildi" : reason.Trim();
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Pending));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				_context.Recipes.Remove(recipe);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(All));
		}

		public async Task<IActionResult> Detail(int id)
		{
			//Recipe ile birlikte ilişkili tablolar da çekiliyor. Include sayesinde tek seferde data geliyor.
			var recipe = await _context.Recipes
				.Include(r => r.Ingredients)
				.Include(r => r.Steps)
				.Include(r => r.Comments)
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.Id == id);

			if (recipe == null)
			{
				return RedirectToAction(nameof(Pending));
			}

			var ownerName = await _context.Users
				.AsNoTracking()
				.Where(u => u.Id == recipe.UserId)
				.Select(u => $"{u.FirstName} {u.LastName}".Trim())
				.FirstOrDefaultAsync() ?? $"Kiler Kullanıcısı #{recipe.UserId}";

			var model = new RecipeDetailViewModel
			{
				Recipe = recipe,
				Ingredients = recipe.Ingredients.OrderBy(i => i.Id).ToList(),
				Steps = recipe.Steps.OrderBy(s => s.Id).ToList(),
				Comments = recipe.Comments.OrderByDescending(c => c.CreatedAt).ToList(),
				OwnerName = ownerName
			};

//Aynı RecipeDetail view’ı hem normal kullanıcı hem admin için kullanıldığı için burada “admin owner değil” diye işaretleniyor.
			ViewBag.IsOwner = false;

			return View("~/Views/App/RecipeDetail.cshtml", model);
		}
	}
}
