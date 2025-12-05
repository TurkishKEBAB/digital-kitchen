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

		private static RecipeCard MapToCard(Recipe recipe)
		{
			return new RecipeCard
			{
				Title = recipe.Title,
				Description = recipe.Description,
				Duration = $"{recipe.CookTime} dk",
				Servings = $"{recipe.Servings} kişi",
				ImagePath = recipe.ImagePath,
				Slug = recipe.Id.ToString()
			};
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

			if (latestRecipes.Any())
			{
				model.FeaturedRecipes = latestRecipes
					.Select(MapToCard)
					.ToList();
			}

			var dietRecipes = await _context.Recipes
				.AsNoTracking()
				.Where(r => !string.IsNullOrWhiteSpace(r.DietTags))
				.OrderByDescending(r => r.CreatedAt)
				.ToListAsync();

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
							Slug = r.Id.ToString()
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
