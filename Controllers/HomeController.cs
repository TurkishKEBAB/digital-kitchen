using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kiler.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Kiler.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly KilerContext _context;

		public HomeController(ILogger<HomeController> logger, KilerContext context)
		{
			_logger = logger;
			_context = context;
		}

				private static RecipeCard MapToCard(Recipe recipe, string ownerName)
		{
			return new RecipeCard
			{
				Title = recipe.Title,
				Description = recipe.Description,
				Duration = $"{recipe.CookTime} dk",
				Servings = $"{recipe.Servings} kişi",
				ImagePath = recipe.ImagePath,
				Slug = recipe.Id.ToString(),
				OwnerName = ownerName
			};
		}

		private static string ResolveOwnerName(IReadOnlyDictionary<int, string> lookup, int userId)
		{
			if (lookup.TryGetValue(userId, out var name) && !string.IsNullOrWhiteSpace(name))
			{
				return name;
			}

			return $"Kiler Kullanıcısı #{userId}";
		}

		private async Task<Dictionary<int, string>> BuildOwnerLookupAsync(IEnumerable<int> userIds)
		{
			var ids = userIds.Where(id => id > 0).Distinct().ToList();
			if (!ids.Any())
			{
				return new Dictionary<int, string>();
			}

			var users = await _context.Users
				.AsNoTracking()
				.Where(u => ids.Contains(u.Id))
				.ToListAsync();

			return users.ToDictionary(
				u => u.Id,
				u =>
				{
					var fullName = $"{u.FirstName} {u.LastName}".Trim();
					return string.IsNullOrWhiteSpace(fullName) ? u.FirstName : fullName;
				});
		}

public async Task<IActionResult> Index()
		{
			if (HttpContext.Session.GetString("IsLoggedIn") == "true")
			{
				return RedirectToAction("Dashboard", "App");
			}

			var model = HomeContentProvider.Create();
			var latestRecipes = await _context.Recipes
				.AsNoTracking()
				.OrderByDescending(r => r.CreatedAt)
				.Take(3)
				.ToListAsync();

			var dietRecipes = await _context.Recipes
				.AsNoTracking()
				.Where(r => !string.IsNullOrWhiteSpace(r.DietTags))
				.OrderByDescending(r => r.CreatedAt)
				.ToListAsync();

			var ownerLookup = await BuildOwnerLookupAsync(
				latestRecipes.Select(r => r.UserId).Concat(dietRecipes.Select(r => r.UserId)));

			if (latestRecipes.Any())
			{
				model.FeaturedRecipes = latestRecipes
					.Select(r => MapToCard(r, ResolveOwnerName(ownerLookup, r.UserId)))
					.ToList();
			}

			if (dietRecipes.Any())
			{
				model.SpecialDietRecipes = dietRecipes
					.Take(3)
					.Select(r =>
					{
						var firstTag = r.DietTags!.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).FirstOrDefault() ?? string.Empty;
						return new RecipeCard
						{
							Title = r.Title,
							Description = r.Description,
							Duration = $"{r.CookTime} dk",
							Servings = $"{r.Servings} kişi",
							ImagePath = r.ImagePath,
							Badge = firstTag,
							Slug = r.Id.ToString(),
							OwnerName = ResolveOwnerName(ownerLookup, r.UserId)
						};
					})
					.ToList();

								model.SpecialDiets = dietRecipes
					.SelectMany(r => r.DietTags!.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()))
					.GroupBy(tag => tag)
					.Select(g => new DietPlan
					{
						Title = g.Key,
						Description = $"{g.Count()} tarif",
						Badge = g.Key
					})
					.ToList();
			}

			var categories = await _context.Recipes
				.AsNoTracking()
				.GroupBy(r => r.Category)
				.Select(g => new CategoryCard
				{
					Title = g.Key,
					RecipeCount = g.Count()
				})
				.OrderByDescending(c => c.RecipeCount)
				.ToListAsync();

			if (categories.Any())
			{
				model.PopularCategories = categories;
			}

			return View(model);
		}

		public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}
	}
}
