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
				.AsNoTracking()
				.OrderByDescending(r => r.CreatedAt)
				.ToListAsync();

			var users = await _context.Users.AsNoTracking().ToListAsync();
			var userLookup = users.ToDictionary(
				u => u.Id,
				u => $"{u.FirstName} {u.LastName}".Trim());

			var categories = await _context.Categories.AsNoTracking().ToListAsync();
			var defaults = new[] { "Ana Yemek", "Tatlı", "Çorba", "Salata", "Kahvaltı", "Atıştırmalık" };
			if (!categories.Any())
			{
				foreach (var cat in defaults)
				{
					_context.Categories.Add(new Category { Name = cat });
				}
				await _context.SaveChangesAsync();
				categories = await _context.Categories.AsNoTracking().ToListAsync();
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
			ViewData["AdminActive"] = "Pending";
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
			var model = await BuildModelAsync("Settings");
			var admin = await _context.Users.FirstOrDefaultAsync(u => u.Email == "admin@kiler.com");
			ViewBag.AdminEmail = admin?.Email ?? "admin@kiler.com";
			// Düz metin parola tutulmadığı için ekranda göstermek amacıyla varsayılan bir değer kullanıyoruz
			ViewBag.AdminPassword = "Admin!234";
			return View("Settings", model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteCategory(string name)
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
				if (category != null)
				{
					_context.Categories.Remove(category);
					await _context.SaveChangesAsync();
				}
			}
			return RedirectToAction(nameof(Categories));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UpdateCategory(string name, string newName)
		{
			if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(newName))
			{
				var oldName = name.Trim();
				var renamed = newName.Trim();

				var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == oldName);
				if (category != null && !string.Equals(oldName, renamed, StringComparison.Ordinal))
				{
					var targetCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Name == renamed);

					if (targetCategory == null)
					{
						category.Name = renamed;
						var recipesToUpdate = await _context.Recipes
							.Where(r => r.Category == oldName)
							.ToListAsync();
						foreach (var recipe in recipesToUpdate)
							recipe.Category = renamed;
					}
					else
					{
						// Hedef isim zaten varsa, tarifleri mevcut hedefe taşı ve eski kategoriyi sil
						var recipesToUpdate = await _context.Recipes
							.Where(r => r.Category == oldName)
							.ToListAsync();
						foreach (var recipe in recipesToUpdate)
							recipe.Category = targetCategory.Name;

						_context.Categories.Remove(category);
					}
					await _context.SaveChangesAsync();
				}
			}
			return RedirectToAction(nameof(Categories));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> AddCategory(string name)
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				var exists = await _context.Categories.AnyAsync(c => c.Name == name);
				if (!exists)
				{
					_context.Categories.Add(new Category { Name = name.Trim() });
					await _context.SaveChangesAsync();
				}
			}
			return RedirectToAction(nameof(Categories));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteUser(int id)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
			if (user != null)
			{
				_context.Users.Remove(user);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Users));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Approve(int id, string? redirectTo)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				recipe.AdminStatus = "Approved";
				recipe.AdminRejectionReason = null;
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(string.IsNullOrWhiteSpace(redirectTo) ? nameof(Pending) : redirectTo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SetPending(int id, string? redirectTo)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				recipe.AdminStatus = "Pending";
				recipe.AdminRejectionReason = null;
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(string.IsNullOrWhiteSpace(redirectTo) ? nameof(Pending) : redirectTo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Reject(int id, string? reason, string? redirectTo)
		{
			var recipe = await _context.Recipes.FirstOrDefaultAsync(r => r.Id == id);
			if (recipe != null)
			{
				recipe.AdminStatus = "Rejected";
				recipe.AdminRejectionReason = string.IsNullOrWhiteSpace(reason) ? "Reddedildi" : reason.Trim();
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(string.IsNullOrWhiteSpace(redirectTo) ? nameof(Pending) : redirectTo);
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

			ViewBag.IsOwner = false;

			return View("~/Views/App/RecipeDetail.cshtml", model);
		}
	}
}
